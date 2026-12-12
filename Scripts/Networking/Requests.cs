using Godot;
using System;
using System.Collections.Generic;
using System.Text;

public class Requests : Control
{
    [Signal] public delegate void UserFound(bool found);
    [Signal] public delegate void TestFound();
    [Signal] public delegate void QuestionsAndAnswersLoaded();
    [Signal] public delegate void MaterialsTest();
    [Signal] public delegate void AllTests();
    [Signal] public delegate void MaterialAdd(int index);
    [Signal] public delegate void GetScore();
    [Signal] public delegate void RequestFailed(string message);

    public enum TypesApi
    {
        TypeGetUser, TypeGetTest, TypeGetQuestionsWithAnswerByGame, TypeGetAllTests,
        TypeGetAllMaterialsTest, TypeGetAllMaterials, TypePostMaterial, TypePostMaterialToTest,
        TypeGetPoints, TypePostZodpovedanaOtazka
    }
    private class PendingRequest
    {
        public TypesApi Type;
        public List<string> Parameters;
        public string Json;
    }
    private readonly Queue<PendingRequest> queue = new Queue<PendingRequest>();
    private HTTPRequest httpRequest;
    private Main main;
    private PendingRequest current;
    private string baseUrl;
    public bool DemoEnabled { get; set; }
    public List<Material> Materials { get; private set; } = new List<Material>();
    public List<string> Tests { get; private set; } = new List<string>();

    public override void _Ready()
    {
        main = GetNode<Main>("/root/Main");
        httpRequest = GetNode<HTTPRequest>("HTTPRequest");
        httpRequest.Timeout = 15;
        httpRequest.Connect("request_completed", this, nameof(OnRequestCompleted));
        baseUrl = System.Environment.GetEnvironmentVariable("LEARNING_QUEST_API_URL") ?? Convert.ToString(ProjectSettings.GetSetting("network/api_base_url"));
        DemoEnabled = Convert.ToBoolean(ProjectSettings.GetSetting("network/demo_mode"));
    }

    public void Request(TypesApi typeAPI, List<string> listOfParam = null) { Enqueue(typeAPI, listOfParam, null); }
    public void Post(TypesApi typeAPI, List<string> list, string jsonParm) { Enqueue(typeAPI, list, jsonParm); }

    private void Enqueue(TypesApi type, List<string> parameters, string json)
    {
        queue.Enqueue(new PendingRequest { Type = type, Parameters = parameters == null ? new List<string>() : new List<string>(parameters), Json = json });
        CallDeferred(nameof(BeginNextRequest));
    }

    public void BeginNextRequest()
    {
        if (current != null || queue.Count == 0) return;
        current = queue.Dequeue();
        try
        {
            if (DemoEnabled) { CompleteDemo(); return; }
            string path;
            HTTPClient.Method method = HTTPClient.Method.Get;
            List<string> p = current.Parameters;
            switch (current.Type)
            {
                case TypesApi.TypeGetUser: path = ApiRoutes.Build(baseUrl, "rpc/getPlayer", "param1", p[0], "param2", p[1]); break;
                case TypesApi.TypeGetTest: path = ApiRoutes.Build(baseUrl, "rpc/getTestOfUser", "param", p[0]); break;
                case TypesApi.TypeGetQuestionsWithAnswerByGame: path = ApiRoutes.Build(baseUrl, "rpc/getQuestionsAndAnswers", "param1", p[0], "param2", p[1]); break;
                case TypesApi.TypeGetAllTests: path = ApiRoutes.Build(baseUrl, "test"); break;
                case TypesApi.TypeGetAllMaterialsTest: path = ApiRoutes.Build(baseUrl, "rpc/getMaterialsTest", "param", p[0]); break;
                case TypesApi.TypeGetPoints: path = ApiRoutes.Build(baseUrl, "rpc/get_game_scores", "param1", p[0], "param2", p[1]); break;
                case TypesApi.TypePostMaterial: path = ApiRoutes.Build(baseUrl, "material", "id", "eq." + p[0]); method = HTTPClient.Method.Patch; break;
                case TypesApi.TypePostMaterialToTest: path = ApiRoutes.Build(baseUrl, "rpc/pridaj_a_aktualizuj_material"); method = HTTPClient.Method.Post; break;
                case TypesApi.TypePostZodpovedanaOtazka: path = ApiRoutes.Build(baseUrl, "zodpovedana_otazka"); method = HTTPClient.Method.Post; break;
                default: throw new ArgumentException("Nepodporovaná požiadavka.");
            }
            Error error = httpRequest.Request(path, new[] { "Content-Type: application/json" }, true, method, current.Json ?? "");
            if (error != Error.Ok) Fail("Požiadavku sa nepodarilo spustiť.");
        }
        catch (Exception error) when (error is ArgumentException || error is IndexOutOfRangeException || error is FormatException)
        {
            Fail("Skontroluj nastavenie API a parametre požiadavky.");
        }
    }

    private void OnRequestCompleted(int result, int responseCode, string[] headers, byte[] body)
    {
        if (current == null) return;
        if (result != (int)HTTPRequest.Result.Success || responseCode < 200 || responseCode >= 300)
        {
            Fail("Server nie je dostupný alebo požiadavku odmietol."); return;
        }
        JSONParseResult parsed = body.Length == 0 ? null : JSON.Parse(Encoding.UTF8.GetString(body));
        if (parsed != null && parsed.Error != Error.Ok) { Fail("Server vrátil neplatný JSON."); return; }
        PendingRequest request = current;
        try
        {
            if (request.Json != null)
            {
                int status = parsed != null && parsed.Result is IConvertible ? Convert.ToInt32(parsed.Result) :
                    request.Type == TypesApi.TypePostMaterial ? 1 : 0;
                Finish(request.Type, status); return;
            }
            if (!(parsed?.Result is Godot.Collections.Array rows)) throw new FormatException();
            switch (request.Type)
            {
                case TypesApi.TypeGetUser:
                    main.User = new Player();
                    if (rows.Count > 0)
                    {
                        Godot.Collections.Dictionary row = (Godot.Collections.Dictionary)rows[0];
                        main.User.UserName = Text(row, "username"); main.User.PlayerName = Text(row, "meno");
                        main.User.PlayerSecondName = Text(row, "priezvisko"); main.User.Admin = Number(row, "admin");
                    }
                    break;
                case TypesApi.TypeGetTest:
                    main.User.Test = new Test();
                    if (rows.Count > 0)
                    {
                        Godot.Collections.Dictionary row = (Godot.Collections.Dictionary)rows[0];
                        main.User.Test.Test_id = Number(row, "id"); main.User.Test.TestName = Text(row, "nazov");
                    }
                    break;
                case TypesApi.TypeGetQuestionsWithAnswerByGame:
                    main.User.Test.clearAll();
                    Dictionary<int, Otazky> questions = new Dictionary<int, Otazky>();
                    foreach (Godot.Collections.Dictionary row in rows)
                    {
                        int id = Number(row, "id_otazka");
                        if (!questions.TryGetValue(id, out Otazky question))
                        {
                            question = new Otazky(id, Text(row, "nazov_otazky"), Number(row, "pocet_bodov"), Number(row, "typ_odpovede"));
                            questions.Add(id, question); main.User.Test.otazky.Add(question);
                        }
                        question.odpovede.Add(new Option(Number(row, "id_odpoved"), Text(row, "text"), Text(row, "obrazok"), Number(row, "spravna_odpoved")));
                    }
                    break;
                case TypesApi.TypeGetAllTests:
                    Tests.Clear();
                    foreach (Godot.Collections.Dictionary row in rows) Tests.Add(Number(row, "id") + "-" + Text(row, "nazov"));
                    break;
                case TypesApi.TypeGetAllMaterialsTest:
                    Materials = new List<Material>();
                    foreach (Godot.Collections.Dictionary row in rows)
                        Materials.Add(new Material { Id = Number(row, "material_id"), UcebnyText = Text(row, "ucebny_text"), Tema = Text(row, "tema") });
                    break;
                case TypesApi.TypeGetPoints:
                    main.Progress.Clear();
                    foreach (Godot.Collections.Dictionary row in rows)
                        main.Progress.Set(Number(row, "hra"), Number(row, "aktualny_pocet"), Number(row, "celkovy_pocet"));
                    break;
            }
            Finish(request.Type);
        }
        catch (Exception error) when (error is FormatException || error is InvalidCastException || error is OverflowException || error is ArgumentException)
        {
            Fail("Odpoveď servera nemá očakávaný formát.");
        }
    }

    private static string Text(Godot.Collections.Dictionary row, string key) { return row.Contains(key) ? Convert.ToString(row[key]) ?? "" : ""; }
    private static int Number(Godot.Collections.Dictionary row, string key) { return row.Contains(key) ? Convert.ToInt32(row[key]) : 0; }

    private void CompleteDemo()
    {
        TypesApi type = current.Type;
        switch (type)
        {
            case TypesApi.TypeGetUser: main.User = new Player(); DemoData.SetPlayer(main.User); main.Progress.Clear(); break;
            case TypesApi.TypeGetTest: DemoData.SetPlayer(main.User); break;
            case TypesApi.TypeGetQuestionsWithAnswerByGame: DemoData.SetQuestions(main.User.Test, int.Parse(current.Parameters[1])); break;
            case TypesApi.TypeGetAllMaterialsTest: Materials = new List<Material>(main.User.Test.LearningTextList); break;
            case TypesApi.TypeGetAllTests: Tests = new List<string> { "1-Základy programovania" }; break;
            case TypesApi.TypePostMaterial:
            case TypesApi.TypePostMaterialToTest: Fail("Úprava materiálov je v ukážkovom režime vypnutá."); return;
        }
        Finish(type);
    }

    private void Finish(TypesApi type, int status = 0)
    {
        current = null;
        switch (type)
        {
            case TypesApi.TypeGetUser: EmitSignal(nameof(UserFound), main.User.UserName != ""); break;
            case TypesApi.TypeGetTest: EmitSignal(nameof(TestFound)); break;
            case TypesApi.TypeGetQuestionsWithAnswerByGame: EmitSignal(nameof(QuestionsAndAnswersLoaded)); break;
            case TypesApi.TypeGetAllMaterialsTest: EmitSignal(nameof(MaterialsTest)); break;
            case TypesApi.TypeGetAllTests: EmitSignal(nameof(AllTests)); break;
            case TypesApi.TypeGetPoints: EmitSignal(nameof(GetScore)); break;
            case TypesApi.TypePostMaterial:
            case TypesApi.TypePostMaterialToTest: EmitSignal(nameof(MaterialAdd), status); break;
        }
        CallDeferred(nameof(BeginNextRequest));
    }

    private void Fail(string message)
    {
        current = null;
        EmitSignal(nameof(RequestFailed), message);
        CallDeferred(nameof(BeginNextRequest));
    }
}
