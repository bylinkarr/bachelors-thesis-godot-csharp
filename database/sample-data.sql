INSERT INTO public.player (username, password, admin, meno, priezvisko)
VALUES ('student', 'student', 0, 'Testovací', 'študent'),
       ('teacher', 'teacher', 1, 'Testovací', 'učiteľ');

DO $$
DECLARE
    test_id integer;
    material_id integer;
    question_id integer;
    answer_id integer;
    game integer;
    question integer;
    answer integer;
    texts text[] := ARRAY['Ktorý typ predstavuje celé číslo?', 'Ktorá hodnota znamená pravdu?', 'Aký je prvý index poľa?'];
    correct text[] := ARRAY['int', 'true', '0'];
    wrong_first text[] := ARRAY['string', 'false', '1'];
    wrong_second text[] := ARRAY['bool', 'null', '2'];
BEGIN
    INSERT INTO public.test (nazov, okruh, datum_vytvorenia)
    VALUES ('Základy programovania', 'Programovanie', CURRENT_TIMESTAMP) RETURNING id INTO test_id;

    INSERT INTO public.testy (id_test, id_user, datum_priradenia)
    VALUES (test_id, 'student', CURRENT_TIMESTAMP), (test_id, 'teacher', CURRENT_TIMESTAMP);

    FOR game IN 1..3 LOOP
        INSERT INTO public.material (tema, ucebny_text)
        VALUES ('Základy programovania', 'Premenná int uchováva celé číslo. Hodnota true znamená pravdu. Prvý index poľa je 0.')
        RETURNING id INTO material_id;
        INSERT INTO public.materialy (id_testu, id_materialu, hra) VALUES (test_id, material_id, game);

        FOR question IN 1..3 LOOP
            INSERT INTO public.otazka (nazov_otazky, pocet_bodov, typ_odpovede, hra)
            VALUES (texts[question], 1, 1, game) RETURNING id INTO question_id;
            INSERT INTO public.otazky (id_test, id_otazky, hra) VALUES (test_id, question_id, game);

            FOR answer IN 1..3 LOOP
                INSERT INTO public.odpoved (text, obrazok, spravna_odpoved)
                VALUES (CASE answer WHEN 1 THEN correct[question] WHEN 2 THEN wrong_first[question] ELSE wrong_second[question] END,
                        '', CASE WHEN answer = 1 THEN 1 ELSE 0 END) RETURNING id INTO answer_id;
                INSERT INTO public.odpovede (id_otazky, id_odpovede) VALUES (question_id, answer_id);
            END LOOP;
        END LOOP;
    END LOOP;
END;
$$;
