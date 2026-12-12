--
-- PostgreSQL database dump
--

-- Dumped from database version 16.2
-- Dumped by pg_dump version 16.2

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Name: api; Type: SCHEMA; Schema: -; Owner: postgres
--

CREATE SCHEMA api;


ALTER SCHEMA api OWNER TO postgres;

--
-- Name: questionandanswer; Type: TYPE; Schema: public; Owner: postgres
--

CREATE TYPE public.questionandanswer AS (
	question_id integer,
	question_name text,
	question_points integer,
	answer_id integer,
	answer_text text,
	answer_image text,
	is_correct boolean
);


ALTER TYPE public.questionandanswer OWNER TO postgres;

--
-- Name: getMaterialsTest(integer); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public."getMaterialsTest"(param integer) RETURNS TABLE(material_id integer, ucebny_text text, tema text)
    LANGUAGE plpgsql
    AS $$
BEGIN
    RETURN QUERY
        SELECT m.id, m.ucebny_text, m.tema
        FROM material m  
        JOIN materialy ms ON m.id = ms.id_materialu 
        WHERE ms.id_testu = param
		order by m.id;
END;
$$;


ALTER FUNCTION public."getMaterialsTest"(param integer) OWNER TO postgres;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: player; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.player (
    username text NOT NULL,
    password text NOT NULL,
    admin integer,
    meno text,
    priezvisko text
);


ALTER TABLE public.player OWNER TO postgres;

--
-- Name: getPlayer(text, text); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public."getPlayer"(param1 text, param2 text) RETURNS SETOF public.player
    LANGUAGE plpgsql
    AS $$
BEGIN
    RETURN QUERY
    SELECT * 
    FROM player as p
    WHERE p.username = param1 AND p.password = param2;
END;
$$;


ALTER FUNCTION public."getPlayer"(param1 text, param2 text) OWNER TO postgres;

--
-- Name: getQuestionsAndAnswers(integer, integer); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public."getQuestionsAndAnswers"(param1 integer, param2 integer) RETURNS TABLE(nazov_otazky text, id_otazka integer, pocet_bodov integer, typ_odpovede integer, id_odpoved integer, text text, obrazok text, spravna_odpoved integer)
    LANGUAGE plpgsql
    AS $$
BEGIN
    RETURN QUERY
        SELECT ot.nazov_otazky, ot.id as id_otazka, ot.pocet_bodov, ot.typ_odpovede, odp.id as id_odpoved, odp.text, odp.obrazok, odp.spravna_odpoved
        FROM otazka ot 
		JOIN otazky otk ON ot.id = otk.id_otazky
		JOIN odpovede odpd ON ot.id = odpd.id_otazky
		JOIN odpoved odp ON odpd.id_odpovede = odp.id
		WHERE otk.id_test = param1 AND ot.hra = param2
		ORDER BY  ot.id ASC ;
END;
$$;


ALTER FUNCTION public."getQuestionsAndAnswers"(param1 integer, param2 integer) OWNER TO postgres;

--
-- Name: getTestOfUser(text); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public."getTestOfUser"(param text) RETURNS TABLE(id integer, nazov text)
    LANGUAGE plpgsql
    AS $$
DECLARE
    posledny_nedokonceny RECORD;
    posledny_dokonceny RECORD;
BEGIN
    -- hľadáme posledný nedokončený test
    SELECT tst.id, tst.nazov INTO posledny_nedokonceny
    FROM testy t
    JOIN test tst ON t.id_test = tst.id
    JOIN player u ON t.id_user = u.username
    WHERE u.username = param AND t.datum_dokoncenia IS NULL
    ORDER BY t.datum_priradenia DESC
    LIMIT 1;

    -- Ak existuje nedokončený test, vrátime ho
    IF posledny_nedokonceny IS NOT NULL THEN
        RETURN QUERY SELECT posledny_nedokonceny.id, posledny_nedokonceny.nazov;
    ELSE
        -- inak hľadáme posledný dokončený test
        SELECT tst.id, tst.nazov INTO posledny_dokonceny
        FROM testy t
        JOIN test tst ON t.id_test = tst.id
        JOIN player u ON t.id_user = u.username
        WHERE u.username = param
        ORDER BY t.datum_dokoncenia DESC
        LIMIT 1;
        
        RETURN QUERY SELECT posledny_dokonceny.id, posledny_dokonceny.nazov;
    END IF;
END;
$$;


ALTER FUNCTION public."getTestOfUser"(param text) OWNER TO postgres;

--
-- Name: get_game_scores(character varying, integer); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.get_game_scores(param1 character varying, param2 integer) RETURNS TABLE(hra integer, aktualny_pocet bigint, celkovy_pocet bigint)
    LANGUAGE plpgsql
    AS $$
BEGIN
    RETURN QUERY
    SELECT
        ot.hra,
        CAST(SUM(otz.pocet_bodov) AS BIGINT) AS aktualny_pocet,
        CAST((SELECT SUM(pocet_bodov) FROM (
            SELECT DISTINCT ON (id_otazky) pocet_bodov
            FROM otazka
            JOIN otazky ON otazka.id = otazky.id_otazky
            WHERE otazky.hra = ot.hra AND otazky.id_test = param2
        ) AS unique_questions) AS BIGINT) AS celkovy_pocet
    FROM otazka otz
    JOIN otazky ot ON otz.id = ot.id_otazky
    JOIN (
        SELECT z1.id_otazka, z1.spravnost
        FROM zodpovedana_otazka z1
        JOIN (
            SELECT id_otazka, MAX(datum_odpovede) AS max_datum
            FROM zodpovedana_otazka
            WHERE id_test = param2 AND id_user = param1
            GROUP BY id_otazka
        ) z2 ON z1.id_otazka = z2.id_otazka AND z1.datum_odpovede = z2.max_datum
        WHERE z1.id_test = param2 AND z1.id_user = param1 AND z1.spravnost = 1
    ) zod ON zod.id_otazka = otz.id
    WHERE ot.id_test = param2
    GROUP BY ot.hra;
END;
$$;


ALTER FUNCTION public.get_game_scores(param1 character varying, param2 integer) OWNER TO postgres;

--
-- Name: pridaj_a_aktualizuj_material(integer, integer, character varying, character varying); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.pridaj_a_aktualizuj_material(param1 integer, param2 integer, param4 character varying, param5 character varying) RETURNS integer
    LANGUAGE plpgsql
    AS $$
DECLARE
    pocet_zaznamov INT;
    existuje_zaznam BOOLEAN;
BEGIN
    -- Kontrola, či už existuje záznam s daným id_materialu a id_testu
    SELECT EXISTS(SELECT 1 FROM materialy WHERE id_materialu = param1 AND id_testu = param2) INTO existuje_zaznam;

    IF existuje_zaznam THEN
        -- Záznam už existuje, funkcia vráti 0
        RETURN 2;
    END IF;

    -- Zistenie počtu záznamov v tabuľke 'materialy' pre daný 'param2' (id_testu)
    SELECT COUNT(*) INTO pocet_zaznamov FROM materialy WHERE id_testu = param2;

    -- Skontrolovanie, či počet záznamov je rovný 3
    IF pocet_zaznamov = 3 THEN
        -- Počet záznamov je rovný 3, funkcia vráti 0
        RETURN 0;
    ELSE
        -- Aktualizácia tabuľky 'material' s novými hodnotami 'param4' (ucebny_text) a 'param5' (tema)
        UPDATE material SET ucebny_text = param4, tema = param5 WHERE id = param1;

        -- Pridanie záznamu do tabuľky 'materialy' s hodnotou 'hra' nastavenou na 'pocet_zaznamov + 1'
        INSERT INTO materialy(id_materialu, id_testu, hra) VALUES (param1, param2, pocet_zaznamov + 1);

        -- Úspešné pridanie a aktualizácia, funkcia vráti 1
        RETURN 1;
    END IF;
END;
$$;


ALTER FUNCTION public.pridaj_a_aktualizuj_material(param1 integer, param2 integer, param4 character varying, param5 character varying) OWNER TO postgres;

--
-- Name: todos; Type: TABLE; Schema: api; Owner: postgres
--

CREATE TABLE api.todos (
    id integer NOT NULL,
    done boolean DEFAULT false NOT NULL,
    task text NOT NULL,
    due timestamp with time zone
);


ALTER TABLE api.todos OWNER TO postgres;

--
-- Name: todos_id_seq; Type: SEQUENCE; Schema: api; Owner: postgres
--

CREATE SEQUENCE api.todos_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE api.todos_id_seq OWNER TO postgres;

--
-- Name: todos_id_seq; Type: SEQUENCE OWNED BY; Schema: api; Owner: postgres
--

ALTER SEQUENCE api.todos_id_seq OWNED BY api.todos.id;


--
-- Name: material; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.material (
    id integer NOT NULL,
    ucebny_text text NOT NULL,
    tema text
);


ALTER TABLE public.material OWNER TO postgres;

--
-- Name: material_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.material_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.material_id_seq OWNER TO postgres;

--
-- Name: material_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.material_id_seq OWNED BY public.material.id;


--
-- Name: materialy; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.materialy (
    id_testu integer NOT NULL,
    id_materialu integer NOT NULL,
    hra integer DEFAULT 0 NOT NULL
);


ALTER TABLE public.materialy OWNER TO postgres;

--
-- Name: odpoved; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.odpoved (
    id integer NOT NULL,
    text text,
    obrazok text,
    spravna_odpoved integer NOT NULL
);


ALTER TABLE public.odpoved OWNER TO postgres;

--
-- Name: odpoved_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.odpoved_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.odpoved_id_seq OWNER TO postgres;

--
-- Name: odpoved_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.odpoved_id_seq OWNED BY public.odpoved.id;


--
-- Name: odpovede; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.odpovede (
    id_otazky integer NOT NULL,
    id_odpovede integer NOT NULL
);


ALTER TABLE public.odpovede OWNER TO postgres;

--
-- Name: otazka; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.otazka (
    id integer NOT NULL,
    nazov_otazky text NOT NULL,
    pocet_bodov integer NOT NULL,
    typ_odpovede integer NOT NULL,
    hra integer NOT NULL
);


ALTER TABLE public.otazka OWNER TO postgres;

--
-- Name: otazka_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.otazka_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.otazka_id_seq OWNER TO postgres;

--
-- Name: otazka_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.otazka_id_seq OWNED BY public.otazka.id;


--
-- Name: otazky; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.otazky (
    id_test integer NOT NULL,
    id_otazky integer NOT NULL,
    hra integer DEFAULT 0 NOT NULL
);


ALTER TABLE public.otazky OWNER TO postgres;

--
-- Name: test; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.test (
    id integer NOT NULL,
    nazov text NOT NULL,
    okruh text,
    datum_vytvorenia timestamp without time zone NOT NULL
);


ALTER TABLE public.test OWNER TO postgres;

--
-- Name: test_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.test_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.test_id_seq OWNER TO postgres;

--
-- Name: test_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.test_id_seq OWNED BY public.test.id;


--
-- Name: testy; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.testy (
    id_test integer NOT NULL,
    id_user text NOT NULL,
    datum_priradenia timestamp without time zone NOT NULL,
    datum_dokoncenia timestamp without time zone
);


ALTER TABLE public.testy OWNER TO postgres;

--
-- Name: zodpovedana_otazka; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.zodpovedana_otazka (
    id integer NOT NULL,
    id_test integer NOT NULL,
    id_otazka integer NOT NULL,
    id_user text NOT NULL,
    spravnost integer NOT NULL,
    datum_odpovede timestamp without time zone NOT NULL
);


ALTER TABLE public.zodpovedana_otazka OWNER TO postgres;

--
-- Name: zodpovedana_otazka_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.zodpovedana_otazka_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.zodpovedana_otazka_id_seq OWNER TO postgres;

--
-- Name: zodpovedana_otazka_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.zodpovedana_otazka_id_seq OWNED BY public.zodpovedana_otazka.id;


--
-- Name: todos id; Type: DEFAULT; Schema: api; Owner: postgres
--

ALTER TABLE ONLY api.todos ALTER COLUMN id SET DEFAULT nextval('api.todos_id_seq'::regclass);


--
-- Name: material id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.material ALTER COLUMN id SET DEFAULT nextval('public.material_id_seq'::regclass);


--
-- Name: odpoved id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.odpoved ALTER COLUMN id SET DEFAULT nextval('public.odpoved_id_seq'::regclass);


--
-- Name: otazka id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.otazka ALTER COLUMN id SET DEFAULT nextval('public.otazka_id_seq'::regclass);


--
-- Name: test id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.test ALTER COLUMN id SET DEFAULT nextval('public.test_id_seq'::regclass);


--
-- Name: zodpovedana_otazka id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.zodpovedana_otazka ALTER COLUMN id SET DEFAULT nextval('public.zodpovedana_otazka_id_seq'::regclass);


--
-- Data for Name: todos; Type: TABLE DATA; Schema: api; Owner: postgres
--

--
-- Data for Name: material; Type: TABLE DATA; Schema: public; Owner: postgres
--

--
-- Data for Name: materialy; Type: TABLE DATA; Schema: public; Owner: postgres
--

--
-- Data for Name: odpoved; Type: TABLE DATA; Schema: public; Owner: postgres
--

--
-- Data for Name: odpovede; Type: TABLE DATA; Schema: public; Owner: postgres
--

--
-- Data for Name: otazka; Type: TABLE DATA; Schema: public; Owner: postgres
--

--
-- Data for Name: otazky; Type: TABLE DATA; Schema: public; Owner: postgres
--

--
-- Data for Name: player; Type: TABLE DATA; Schema: public; Owner: postgres
--

--
-- Data for Name: test; Type: TABLE DATA; Schema: public; Owner: postgres
--

--
-- Data for Name: testy; Type: TABLE DATA; Schema: public; Owner: postgres
--

--
-- Data for Name: zodpovedana_otazka; Type: TABLE DATA; Schema: public; Owner: postgres
--

--
-- Name: todos_id_seq; Type: SEQUENCE SET; Schema: api; Owner: postgres
--



--
-- Name: material_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--



--
-- Name: odpoved_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--



--
-- Name: otazka_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--



--
-- Name: test_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--



--
-- Name: zodpovedana_otazka_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--



--
-- Name: todos todos_pkey; Type: CONSTRAINT; Schema: api; Owner: postgres
--

ALTER TABLE ONLY api.todos
    ADD CONSTRAINT todos_pkey PRIMARY KEY (id);


--
-- Name: testy Testy_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.testy
    ADD CONSTRAINT "Testy_pkey" PRIMARY KEY (id_user, id_test);


--
-- Name: material material_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.material
    ADD CONSTRAINT material_pkey PRIMARY KEY (id);


--
-- Name: materialy materialy_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.materialy
    ADD CONSTRAINT materialy_pkey PRIMARY KEY (id_materialu, id_testu);


--
-- Name: odpoved odpoved_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.odpoved
    ADD CONSTRAINT odpoved_pkey PRIMARY KEY (id);


--
-- Name: odpovede odpovede_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.odpovede
    ADD CONSTRAINT odpovede_pkey PRIMARY KEY (id_otazky, id_odpovede);


--
-- Name: otazka otazka_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.otazka
    ADD CONSTRAINT otazka_pkey PRIMARY KEY (id);


--
-- Name: otazky otazky_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.otazky
    ADD CONSTRAINT otazky_pkey PRIMARY KEY (id_test, id_otazky);


--
-- Name: test test_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.test
    ADD CONSTRAINT test_pkey PRIMARY KEY (id);


--
-- Name: player user_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.player
    ADD CONSTRAINT user_pkey PRIMARY KEY (username);


--
-- Name: zodpovedana_otazka zodpovedana_otazka_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.zodpovedana_otazka
    ADD CONSTRAINT zodpovedana_otazka_pkey PRIMARY KEY (id);


--
-- Name: testy Testy_id_player_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.testy
    ADD CONSTRAINT "Testy_id_player_fkey" FOREIGN KEY (id_user) REFERENCES public.player(username);


--
-- Name: testy Testy_id_test_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.testy
    ADD CONSTRAINT "Testy_id_test_fkey" FOREIGN KEY (id_test) REFERENCES public.test(id);


--
-- Name: odpovede id_odpovede; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.odpovede
    ADD CONSTRAINT id_odpovede FOREIGN KEY (id_odpovede) REFERENCES public.odpoved(id) NOT VALID;


--
-- Name: odpovede id_otazky; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.odpovede
    ADD CONSTRAINT id_otazky FOREIGN KEY (id_otazky) REFERENCES public.otazka(id) NOT VALID;


--
-- Name: materialy materialy_id_materialu_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.materialy
    ADD CONSTRAINT materialy_id_materialu_fkey FOREIGN KEY (id_materialu) REFERENCES public.material(id);


--
-- Name: materialy materialy_id_testu_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.materialy
    ADD CONSTRAINT materialy_id_testu_fkey FOREIGN KEY (id_testu) REFERENCES public.test(id);


--
-- Name: otazky otazky_id_otazky_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.otazky
    ADD CONSTRAINT otazky_id_otazky_fkey FOREIGN KEY (id_otazky) REFERENCES public.otazka(id);


--
-- Name: otazky otazky_id_test_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.otazky
    ADD CONSTRAINT otazky_id_test_fkey FOREIGN KEY (id_test) REFERENCES public.test(id);


--
-- Name: zodpovedana_otazka zodpovedana_otazka_id_otazka_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.zodpovedana_otazka
    ADD CONSTRAINT zodpovedana_otazka_id_otazka_fkey FOREIGN KEY (id_otazka) REFERENCES public.otazka(id);


--
-- Name: zodpovedana_otazka zodpovedana_otazka_id_test_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.zodpovedana_otazka
    ADD CONSTRAINT zodpovedana_otazka_id_test_fkey FOREIGN KEY (id_test) REFERENCES public.test(id);


--
-- Name: zodpovedana_otazka zodpovedana_otazka_id_user_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.zodpovedana_otazka
    ADD CONSTRAINT zodpovedana_otazka_id_user_fkey FOREIGN KEY (id_user) REFERENCES public.player(username);


--
-- Name: SCHEMA api; Type: ACL; Schema: -; Owner: postgres
--



--
-- Name: SCHEMA public; Type: ACL; Schema: -; Owner: pg_database_owner
--



--
-- Name: TABLE player; Type: ACL; Schema: public; Owner: postgres
--



--
-- Name: TABLE todos; Type: ACL; Schema: api; Owner: postgres
--



--
-- Name: TABLE material; Type: ACL; Schema: public; Owner: postgres
--



--
-- Name: TABLE materialy; Type: ACL; Schema: public; Owner: postgres
--



--
-- Name: TABLE odpoved; Type: ACL; Schema: public; Owner: postgres
--



--
-- Name: TABLE otazka; Type: ACL; Schema: public; Owner: postgres
--



--
-- Name: TABLE otazky; Type: ACL; Schema: public; Owner: postgres
--



--
-- Name: TABLE test; Type: ACL; Schema: public; Owner: postgres
--



--
-- Name: TABLE testy; Type: ACL; Schema: public; Owner: postgres
--



--
-- Name: TABLE zodpovedana_otazka; Type: ACL; Schema: public; Owner: postgres
--



--
-- PostgreSQL database dump complete
--

