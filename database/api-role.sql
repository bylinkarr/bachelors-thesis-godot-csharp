DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'learning_quest_api') THEN
        CREATE ROLE learning_quest_api NOLOGIN;
    END IF;
END;
$$;

GRANT USAGE ON SCHEMA public TO learning_quest_api;
GRANT SELECT ON ALL TABLES IN SCHEMA public TO learning_quest_api;
GRANT INSERT ON public.zodpovedana_otazka, public.materialy TO learning_quest_api;
GRANT UPDATE ON public.material TO learning_quest_api;
GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO learning_quest_api;
GRANT EXECUTE ON ALL FUNCTIONS IN SCHEMA public TO learning_quest_api;
