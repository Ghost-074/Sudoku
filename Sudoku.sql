--
-- PostgreSQL database dump
--

-- Dumped from database version 17.2
-- Dumped by pg_dump version 17.2

-- Started on 2026-12-02 14:07:48

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 217 (class 1259 OID 48885)
-- Name: daily_series; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.daily_series (
    id integer NOT NULL,
    user_id integer NOT NULL,
    daily_sudoku_id integer NOT NULL
);


--
-- TOC entry 218 (class 1259 OID 48888)
-- Name: daily_series_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.daily_series_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- TOC entry 4902 (class 0 OID 0)
-- Dependencies: 218
-- Name: daily_series_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.daily_series_id_seq OWNED BY public.daily_series.id;


--
-- TOC entry 219 (class 1259 OID 48889)
-- Name: daily_sudoku; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.daily_sudoku (
    id integer NOT NULL,
    sudoku_id integer NOT NULL,
    date date NOT NULL,
    save_path character varying(255)
);


--
-- TOC entry 220 (class 1259 OID 48892)
-- Name: daily_sudoku_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.daily_sudoku_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- TOC entry 4903 (class 0 OID 0)
-- Dependencies: 220
-- Name: daily_sudoku_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.daily_sudoku_id_seq OWNED BY public.daily_sudoku.id;


--
-- TOC entry 221 (class 1259 OID 48893)
-- Name: levels; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.levels (
    id integer NOT NULL,
    level_name character varying(50) NOT NULL
);


--
-- TOC entry 222 (class 1259 OID 48896)
-- Name: levels_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.levels_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- TOC entry 4904 (class 0 OID 0)
-- Dependencies: 222
-- Name: levels_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.levels_id_seq OWNED BY public.levels.id;


--
-- TOC entry 223 (class 1259 OID 48897)
-- Name: series; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.series (
    id integer NOT NULL,
    user_id integer NOT NULL,
    current_count integer DEFAULT 0,
    max_count integer DEFAULT 0
);


--
-- TOC entry 224 (class 1259 OID 48902)
-- Name: series_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.series_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- TOC entry 4905 (class 0 OID 0)
-- Dependencies: 224
-- Name: series_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.series_id_seq OWNED BY public.series.id;


--
-- TOC entry 225 (class 1259 OID 48903)
-- Name: seves; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.seves (
    id integer NOT NULL,
    sudoku_id integer NOT NULL,
    user_id integer NOT NULL,
    file_path character varying(255) NOT NULL,
    save_time timestamp without time zone DEFAULT CURRENT_TIMESTAMP
);


--
-- TOC entry 226 (class 1259 OID 48907)
-- Name: seves_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.seves_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- TOC entry 4906 (class 0 OID 0)
-- Dependencies: 226
-- Name: seves_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.seves_id_seq OWNED BY public.seves.id;


--
-- TOC entry 227 (class 1259 OID 48908)
-- Name: sudokus; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.sudokus (
    id integer NOT NULL,
    file_path character varying(255) NOT NULL,
    level_id integer NOT NULL
);


--
-- TOC entry 228 (class 1259 OID 48911)
-- Name: sudokus_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.sudokus_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- TOC entry 4907 (class 0 OID 0)
-- Dependencies: 228
-- Name: sudokus_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.sudokus_id_seq OWNED BY public.sudokus.id;


--
-- TOC entry 229 (class 1259 OID 48912)
-- Name: tournament_results; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.tournament_results (
    id integer NOT NULL,
    user_id integer NOT NULL,
    tournament_id integer NOT NULL,
    solution_time interval,
    is_solved boolean DEFAULT false
);


--
-- TOC entry 230 (class 1259 OID 48916)
-- Name: tournament_results_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.tournament_results_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- TOC entry 4908 (class 0 OID 0)
-- Dependencies: 230
-- Name: tournament_results_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.tournament_results_id_seq OWNED BY public.tournament_results.id;


--
-- TOC entry 231 (class 1259 OID 48917)
-- Name: tournaments; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.tournaments (
    id integer NOT NULL,
    name_tournament character varying(100) NOT NULL,
    start_date date NOT NULL,
    end_date date
);


--
-- TOC entry 232 (class 1259 OID 48920)
-- Name: tournaments_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.tournaments_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- TOC entry 4909 (class 0 OID 0)
-- Dependencies: 232
-- Name: tournaments_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.tournaments_id_seq OWNED BY public.tournaments.id;


--
-- TOC entry 233 (class 1259 OID 48921)
-- Name: users; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.users (
    id integer NOT NULL,
    login character varying(50) NOT NULL,
    password_hash character varying(255) NOT NULL,
    phone character varying(20) NOT NULL
);


--
-- TOC entry 234 (class 1259 OID 48924)
-- Name: users_id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public.users_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- TOC entry 4910 (class 0 OID 0)
-- Dependencies: 234
-- Name: users_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public.users_id_seq OWNED BY public.users.id;


--
-- TOC entry 4681 (class 2604 OID 48925)
-- Name: daily_series id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.daily_series ALTER COLUMN id SET DEFAULT nextval('public.daily_series_id_seq'::regclass);


--
-- TOC entry 4682 (class 2604 OID 48926)
-- Name: daily_sudoku id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.daily_sudoku ALTER COLUMN id SET DEFAULT nextval('public.daily_sudoku_id_seq'::regclass);


--
-- TOC entry 4683 (class 2604 OID 48927)
-- Name: levels id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.levels ALTER COLUMN id SET DEFAULT nextval('public.levels_id_seq'::regclass);


--
-- TOC entry 4684 (class 2604 OID 48928)
-- Name: series id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.series ALTER COLUMN id SET DEFAULT nextval('public.series_id_seq'::regclass);


--
-- TOC entry 4687 (class 2604 OID 48929)
-- Name: seves id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.seves ALTER COLUMN id SET DEFAULT nextval('public.seves_id_seq'::regclass);


--
-- TOC entry 4689 (class 2604 OID 48930)
-- Name: sudokus id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.sudokus ALTER COLUMN id SET DEFAULT nextval('public.sudokus_id_seq'::regclass);


--
-- TOC entry 4690 (class 2604 OID 48931)
-- Name: tournament_results id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.tournament_results ALTER COLUMN id SET DEFAULT nextval('public.tournament_results_id_seq'::regclass);


--
-- TOC entry 4692 (class 2604 OID 48932)
-- Name: tournaments id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.tournaments ALTER COLUMN id SET DEFAULT nextval('public.tournaments_id_seq'::regclass);


--
-- TOC entry 4693 (class 2604 OID 48933)
-- Name: users id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.users ALTER COLUMN id SET DEFAULT nextval('public.users_id_seq'::regclass);


--
-- TOC entry 4879 (class 0 OID 48885)
-- Dependencies: 217
-- Data for Name: daily_series; Type: TABLE DATA; Schema: public; Owner: -
--



--
-- TOC entry 4881 (class 0 OID 48889)
-- Dependencies: 219
-- Data for Name: daily_sudoku; Type: TABLE DATA; Schema: public; Owner: -
--



--
-- TOC entry 4883 (class 0 OID 48893)
-- Dependencies: 221
-- Data for Name: levels; Type: TABLE DATA; Schema: public; Owner: -
--



--
-- TOC entry 4885 (class 0 OID 48897)
-- Dependencies: 223
-- Data for Name: series; Type: TABLE DATA; Schema: public; Owner: -
--



--
-- TOC entry 4887 (class 0 OID 48903)
-- Dependencies: 225
-- Data for Name: seves; Type: TABLE DATA; Schema: public; Owner: -
--



--
-- TOC entry 4889 (class 0 OID 48908)
-- Dependencies: 227
-- Data for Name: sudokus; Type: TABLE DATA; Schema: public; Owner: -
--



--
-- TOC entry 4891 (class 0 OID 48912)
-- Dependencies: 229
-- Data for Name: tournament_results; Type: TABLE DATA; Schema: public; Owner: -
--



--
-- TOC entry 4893 (class 0 OID 48917)
-- Dependencies: 231
-- Data for Name: tournaments; Type: TABLE DATA; Schema: public; Owner: -
--



--
-- TOC entry 4895 (class 0 OID 48921)
-- Dependencies: 233
-- Data for Name: users; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.users VALUES (1, 'pidor', '1234567890', '81234567890');


--
-- TOC entry 4911 (class 0 OID 0)
-- Dependencies: 218
-- Name: daily_series_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.daily_series_id_seq', 1, false);


--
-- TOC entry 4912 (class 0 OID 0)
-- Dependencies: 220
-- Name: daily_sudoku_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.daily_sudoku_id_seq', 1, false);


--
-- TOC entry 4913 (class 0 OID 0)
-- Dependencies: 222
-- Name: levels_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.levels_id_seq', 1, false);


--
-- TOC entry 4914 (class 0 OID 0)
-- Dependencies: 224
-- Name: series_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.series_id_seq', 1, false);


--
-- TOC entry 4915 (class 0 OID 0)
-- Dependencies: 226
-- Name: seves_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.seves_id_seq', 1, false);


--
-- TOC entry 4916 (class 0 OID 0)
-- Dependencies: 228
-- Name: sudokus_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.sudokus_id_seq', 1, false);


--
-- TOC entry 4917 (class 0 OID 0)
-- Dependencies: 230
-- Name: tournament_results_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.tournament_results_id_seq', 1, false);


--
-- TOC entry 4918 (class 0 OID 0)
-- Dependencies: 232
-- Name: tournaments_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.tournaments_id_seq', 1, false);


--
-- TOC entry 4919 (class 0 OID 0)
-- Dependencies: 234
-- Name: users_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.users_id_seq', 1, true);


--
-- TOC entry 4695 (class 2606 OID 48935)
-- Name: daily_series daily_series_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.daily_series
    ADD CONSTRAINT daily_series_pkey PRIMARY KEY (id);


--
-- TOC entry 4699 (class 2606 OID 48937)
-- Name: daily_sudoku daily_sudoku_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.daily_sudoku
    ADD CONSTRAINT daily_sudoku_pkey PRIMARY KEY (id);


--
-- TOC entry 4702 (class 2606 OID 48939)
-- Name: levels levels_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.levels
    ADD CONSTRAINT levels_pkey PRIMARY KEY (id);


--
-- TOC entry 4705 (class 2606 OID 48941)
-- Name: series series_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.series
    ADD CONSTRAINT series_pkey PRIMARY KEY (id);


--
-- TOC entry 4709 (class 2606 OID 48943)
-- Name: seves seves_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.seves
    ADD CONSTRAINT seves_pkey PRIMARY KEY (id);


--
-- TOC entry 4712 (class 2606 OID 48945)
-- Name: sudokus sudokus_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.sudokus
    ADD CONSTRAINT sudokus_pkey PRIMARY KEY (id);


--
-- TOC entry 4716 (class 2606 OID 48947)
-- Name: tournament_results tournament_results_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.tournament_results
    ADD CONSTRAINT tournament_results_pkey PRIMARY KEY (id);


--
-- TOC entry 4718 (class 2606 OID 48949)
-- Name: tournaments tournaments_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.tournaments
    ADD CONSTRAINT tournaments_pkey PRIMARY KEY (id);


--
-- TOC entry 4720 (class 2606 OID 48951)
-- Name: users users_login_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT users_login_key UNIQUE (login);


--
-- TOC entry 4722 (class 2606 OID 49009)
-- Name: users users_phone_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT users_phone_key UNIQUE (phone);


--
-- TOC entry 4724 (class 2606 OID 48953)
-- Name: users users_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT users_pkey PRIMARY KEY (id);


--
-- TOC entry 4696 (class 1259 OID 48954)
-- Name: idx_daily_series_daily; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_daily_series_daily ON public.daily_series USING btree (daily_sudoku_id);


--
-- TOC entry 4697 (class 1259 OID 48955)
-- Name: idx_daily_series_user; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_daily_series_user ON public.daily_series USING btree (user_id);


--
-- TOC entry 4700 (class 1259 OID 48956)
-- Name: idx_daily_sudoku_sudoku; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_daily_sudoku_sudoku ON public.daily_sudoku USING btree (sudoku_id);


--
-- TOC entry 4703 (class 1259 OID 48957)
-- Name: idx_series_user; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_series_user ON public.series USING btree (user_id);


--
-- TOC entry 4706 (class 1259 OID 48958)
-- Name: idx_seves_sudoku; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_seves_sudoku ON public.seves USING btree (sudoku_id);


--
-- TOC entry 4707 (class 1259 OID 48959)
-- Name: idx_seves_user; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_seves_user ON public.seves USING btree (user_id);


--
-- TOC entry 4710 (class 1259 OID 48960)
-- Name: idx_sudokus_level; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_sudokus_level ON public.sudokus USING btree (level_id);


--
-- TOC entry 4713 (class 1259 OID 48961)
-- Name: idx_tr_result_tournament; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_tr_result_tournament ON public.tournament_results USING btree (tournament_id);


--
-- TOC entry 4714 (class 1259 OID 48962)
-- Name: idx_tr_result_user; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_tr_result_user ON public.tournament_results USING btree (user_id);


--
-- TOC entry 4725 (class 2606 OID 48963)
-- Name: daily_series fk_daily_series_daily; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.daily_series
    ADD CONSTRAINT fk_daily_series_daily FOREIGN KEY (daily_sudoku_id) REFERENCES public.daily_sudoku(id) ON DELETE CASCADE;


--
-- TOC entry 4726 (class 2606 OID 48968)
-- Name: daily_series fk_daily_series_user; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.daily_series
    ADD CONSTRAINT fk_daily_series_user FOREIGN KEY (user_id) REFERENCES public.users(id) ON DELETE CASCADE;


--
-- TOC entry 4727 (class 2606 OID 48973)
-- Name: daily_sudoku fk_daily_sudoku_sudoku; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.daily_sudoku
    ADD CONSTRAINT fk_daily_sudoku_sudoku FOREIGN KEY (sudoku_id) REFERENCES public.sudokus(id) ON DELETE CASCADE;


--
-- TOC entry 4728 (class 2606 OID 48978)
-- Name: series fk_series_user; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.series
    ADD CONSTRAINT fk_series_user FOREIGN KEY (user_id) REFERENCES public.users(id) ON DELETE CASCADE;


--
-- TOC entry 4729 (class 2606 OID 48983)
-- Name: seves fk_seves_sudoku; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.seves
    ADD CONSTRAINT fk_seves_sudoku FOREIGN KEY (sudoku_id) REFERENCES public.sudokus(id) ON DELETE CASCADE;


--
-- TOC entry 4730 (class 2606 OID 48988)
-- Name: seves fk_seves_user; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.seves
    ADD CONSTRAINT fk_seves_user FOREIGN KEY (user_id) REFERENCES public.users(id) ON DELETE CASCADE;


--
-- TOC entry 4731 (class 2606 OID 48993)
-- Name: sudokus fk_sudoku_level; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.sudokus
    ADD CONSTRAINT fk_sudoku_level FOREIGN KEY (level_id) REFERENCES public.levels(id) ON DELETE RESTRICT;


--
-- TOC entry 4732 (class 2606 OID 48998)
-- Name: tournament_results fk_tr_result_tournament; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.tournament_results
    ADD CONSTRAINT fk_tr_result_tournament FOREIGN KEY (tournament_id) REFERENCES public.tournaments(id) ON DELETE CASCADE;


--
-- TOC entry 4733 (class 2606 OID 49003)
-- Name: tournament_results fk_tr_result_user; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.tournament_results
    ADD CONSTRAINT fk_tr_result_user FOREIGN KEY (user_id) REFERENCES public.users(id) ON DELETE CASCADE;


-- Completed on 2026-12-02 14:07:48

--
-- PostgreSQL database dump complete
--

