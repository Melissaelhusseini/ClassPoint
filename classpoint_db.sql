--
-- PostgreSQL database dump
--

\restrict Ov0pdIsnMYsT5uYJlRfE1da5UL9mmUbFTnbMAkhGpHld18GOc2ncr4bR9401gvo

-- Dumped from database version 18.0
-- Dumped by pg_dump version 18.0

-- Started on 2026-02-03 21:48:44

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
-- TOC entry 226 (class 1259 OID 16539)
-- Name: choices; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.choices (
    choice_id integer NOT NULL,
    slide_id integer NOT NULL,
    label character(1) NOT NULL,
    text character varying(255) NOT NULL,
    is_correct boolean DEFAULT false
);


ALTER TABLE public.choices OWNER TO postgres;

--
-- TOC entry 225 (class 1259 OID 16538)
-- Name: choices_choice_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.choices_choice_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.choices_choice_id_seq OWNER TO postgres;

--
-- TOC entry 5144 (class 0 OID 0)
-- Dependencies: 225
-- Name: choices_choice_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.choices_choice_id_seq OWNED BY public.choices.choice_id;


--
-- TOC entry 231 (class 1259 OID 16677)
-- Name: class_students; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.class_students (
    class_id integer NOT NULL,
    student_id integer NOT NULL
);


ALTER TABLE public.class_students OWNER TO postgres;

--
-- TOC entry 222 (class 1259 OID 16498)
-- Name: classes; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.classes (
    class_id integer NOT NULL,
    teacher_id integer NOT NULL,
    class_code character varying(10) NOT NULL,
    status character varying(10) DEFAULT 'active'::character varying NOT NULL,
    created_at timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    ended_at timestamp with time zone,
    CONSTRAINT classes_status_check CHECK (((status)::text = ANY ((ARRAY['active'::character varying, 'closed'::character varying])::text[])))
);


ALTER TABLE public.classes OWNER TO postgres;

--
-- TOC entry 221 (class 1259 OID 16497)
-- Name: classes_class_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.classes_class_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.classes_class_id_seq OWNER TO postgres;

--
-- TOC entry 5148 (class 0 OID 0)
-- Dependencies: 221
-- Name: classes_class_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.classes_class_id_seq OWNED BY public.classes.class_id;


--
-- TOC entry 235 (class 1259 OID 16733)
-- Name: question_runs; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.question_runs (
    run_id integer NOT NULL,
    slide_id integer NOT NULL,
    class_id integer NOT NULL,
    started_at timestamp without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    closed_at timestamp without time zone,
    duration_seconds integer,
    total_responses integer DEFAULT 0,
    status character varying(10) DEFAULT 'open'::character varying,
    CONSTRAINT question_runs_status_check CHECK (((status)::text = ANY ((ARRAY['open'::character varying, 'closed'::character varying])::text[])))
);


ALTER TABLE public.question_runs OWNER TO postgres;

--
-- TOC entry 234 (class 1259 OID 16732)
-- Name: question_runs_run_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.question_runs_run_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.question_runs_run_id_seq OWNER TO postgres;

--
-- TOC entry 5151 (class 0 OID 0)
-- Dependencies: 234
-- Name: question_runs_run_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.question_runs_run_id_seq OWNED BY public.question_runs.run_id;


--
-- TOC entry 230 (class 1259 OID 16667)
-- Name: quizzes; Type: TABLE; Schema: public; Owner: classpoint_user
--

CREATE TABLE public.quizzes (
    id integer NOT NULL,
    owner_id integer,
    class_code character varying(50),
    question text,
    options text[],
    correct_index integer,
    allow_multiple boolean,
    has_correct_answer boolean,
    created_at timestamp without time zone DEFAULT now()
);


ALTER TABLE public.quizzes OWNER TO classpoint_user;

--
-- TOC entry 229 (class 1259 OID 16666)
-- Name: quizzes_id_seq; Type: SEQUENCE; Schema: public; Owner: classpoint_user
--

CREATE SEQUENCE public.quizzes_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.quizzes_id_seq OWNER TO classpoint_user;

--
-- TOC entry 5152 (class 0 OID 0)
-- Dependencies: 229
-- Name: quizzes_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: classpoint_user
--

ALTER SEQUENCE public.quizzes_id_seq OWNED BY public.quizzes.id;


--
-- TOC entry 228 (class 1259 OID 16556)
-- Name: responses; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.responses (
    response_id integer NOT NULL,
    slide_id integer NOT NULL,
    class_id integer NOT NULL,
    student_id integer NOT NULL,
    choice_id integer,
    short_answer text,
    submitted_at timestamp without time zone DEFAULT CURRENT_TIMESTAMP
);


ALTER TABLE public.responses OWNER TO postgres;

--
-- TOC entry 227 (class 1259 OID 16555)
-- Name: responses_response_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.responses_response_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.responses_response_id_seq OWNER TO postgres;

--
-- TOC entry 5154 (class 0 OID 0)
-- Dependencies: 227
-- Name: responses_response_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.responses_response_id_seq OWNED BY public.responses.response_id;


--
-- TOC entry 237 (class 1259 OID 16758)
-- Name: run_responses; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.run_responses (
    run_response_id integer NOT NULL,
    run_id integer NOT NULL,
    student_id integer NOT NULL,
    choice_id integer,
    short_answer text,
    submitted_at timestamp without time zone DEFAULT CURRENT_TIMESTAMP
);


ALTER TABLE public.run_responses OWNER TO postgres;

--
-- TOC entry 236 (class 1259 OID 16757)
-- Name: run_responses_run_response_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.run_responses_run_response_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.run_responses_run_response_id_seq OWNER TO postgres;

--
-- TOC entry 5157 (class 0 OID 0)
-- Dependencies: 236
-- Name: run_responses_run_response_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.run_responses_run_response_id_seq OWNED BY public.run_responses.run_response_id;


--
-- TOC entry 233 (class 1259 OID 16707)
-- Name: run_submissions; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.run_submissions (
    submission_id integer NOT NULL,
    run_id integer NOT NULL,
    student_id integer NOT NULL,
    submitted_at timestamp without time zone DEFAULT now()
);


ALTER TABLE public.run_submissions OWNER TO postgres;

--
-- TOC entry 232 (class 1259 OID 16706)
-- Name: run_submissions_submission_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.run_submissions_submission_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.run_submissions_submission_id_seq OWNER TO postgres;

--
-- TOC entry 5159 (class 0 OID 0)
-- Dependencies: 232
-- Name: run_submissions_submission_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.run_submissions_submission_id_seq OWNED BY public.run_submissions.submission_id;


--
-- TOC entry 224 (class 1259 OID 16519)
-- Name: slides; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.slides (
    slide_id integer NOT NULL,
    class_id integer NOT NULL,
    slide_number integer,
    question_text text,
    question_type character varying(20),
    num_choices integer,
    allow_multiple boolean DEFAULT false,
    has_correct_answer boolean DEFAULT false,
    correct_choices character varying(20),
    created_at timestamp without time zone DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT slides_question_type_check CHECK (((question_type)::text = ANY ((ARRAY['multiple_choice'::character varying, 'true_false'::character varying, 'short_answer'::character varying])::text[])))
);


ALTER TABLE public.slides OWNER TO postgres;

--
-- TOC entry 223 (class 1259 OID 16518)
-- Name: slides_slide_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.slides_slide_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.slides_slide_id_seq OWNER TO postgres;

--
-- TOC entry 5161 (class 0 OID 0)
-- Dependencies: 223
-- Name: slides_slide_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.slides_slide_id_seq OWNED BY public.slides.slide_id;


--
-- TOC entry 220 (class 1259 OID 16448)
-- Name: users; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.users (
    id integer NOT NULL,
    email character varying(255) NOT NULL,
    password_hash character varying(255) NOT NULL,
    fullname character varying(255),
    created_at timestamp without time zone DEFAULT CURRENT_TIMESTAMP,
    role character varying(20) DEFAULT 'student'::character varying NOT NULL,
    CONSTRAINT users_role_check CHECK (((role)::text = ANY ((ARRAY['teacher'::character varying, 'student'::character varying])::text[])))
);


ALTER TABLE public.users OWNER TO postgres;

--
-- TOC entry 219 (class 1259 OID 16447)
-- Name: users_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.users_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.users_id_seq OWNER TO postgres;

--
-- TOC entry 5164 (class 0 OID 0)
-- Dependencies: 219
-- Name: users_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.users_id_seq OWNED BY public.users.id;


--
-- TOC entry 4911 (class 2604 OID 16542)
-- Name: choices choice_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.choices ALTER COLUMN choice_id SET DEFAULT nextval('public.choices_choice_id_seq'::regclass);


--
-- TOC entry 4904 (class 2604 OID 16501)
-- Name: classes class_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.classes ALTER COLUMN class_id SET DEFAULT nextval('public.classes_class_id_seq'::regclass);


--
-- TOC entry 4919 (class 2604 OID 16736)
-- Name: question_runs run_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.question_runs ALTER COLUMN run_id SET DEFAULT nextval('public.question_runs_run_id_seq'::regclass);


--
-- TOC entry 4915 (class 2604 OID 16670)
-- Name: quizzes id; Type: DEFAULT; Schema: public; Owner: classpoint_user
--

ALTER TABLE ONLY public.quizzes ALTER COLUMN id SET DEFAULT nextval('public.quizzes_id_seq'::regclass);


--
-- TOC entry 4913 (class 2604 OID 16559)
-- Name: responses response_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.responses ALTER COLUMN response_id SET DEFAULT nextval('public.responses_response_id_seq'::regclass);


--
-- TOC entry 4923 (class 2604 OID 16761)
-- Name: run_responses run_response_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.run_responses ALTER COLUMN run_response_id SET DEFAULT nextval('public.run_responses_run_response_id_seq'::regclass);


--
-- TOC entry 4917 (class 2604 OID 16710)
-- Name: run_submissions submission_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.run_submissions ALTER COLUMN submission_id SET DEFAULT nextval('public.run_submissions_submission_id_seq'::regclass);


--
-- TOC entry 4907 (class 2604 OID 16522)
-- Name: slides slide_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.slides ALTER COLUMN slide_id SET DEFAULT nextval('public.slides_slide_id_seq'::regclass);


--
-- TOC entry 4901 (class 2604 OID 16451)
-- Name: users id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users ALTER COLUMN id SET DEFAULT nextval('public.users_id_seq'::regclass);


--
-- TOC entry 5125 (class 0 OID 16539)
-- Dependencies: 226
-- Data for Name: choices; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.choices (choice_id, slide_id, label, text, is_correct) FROM stdin;
1	11	A	A|Correct Answer|True	t
2	11	B	B|Correct Answer|False	f
3	11	C	C|Correct Answer|False	f
4	11	D	D|Correct Answer|False	f
5	29	A	A|Correct Answer|False	f
6	29	B	B|Correct Answer|True	t
7	29	C	C|Correct Answer|False	f
8	29	D	D|Correct Answer|False	f
9	30	A	A|Correct Answer|True	t
10	30	B	B|Correct Answer|False	f
11	30	C	C|Correct Answer|False	f
12	30	D	D|Correct Answer|False	f
13	31	A	A|Correct Answer|False	f
14	31	B	B|Correct Answer|False	f
15	31	C	C|Correct Answer|False	f
16	35	H	ello	t
17	35	H	i	f
18	36	A	Hello	t
19	36	B	Hi	f
20	37	A	Platypus	t
21	37	B	Bat	f
22	37	C	Pangolin	f
23	37	D	Hummingbird	f
24	39	A	Yes	t
25	39	B	No	f
26	39	C	Neutral	f
27	40	A	Yes	t
28	40	B	no	f
29	42	A	Multiple Choice	f
30	43	A	Platypus	t
31	43	B	Bat	f
32	43	C	Pangolin	f
33	43	D	Hummingbird	f
34	44	A	Platypus	f
35	44	B	Bat	t
36	44	C	Pangolin	f
37	44	D	Hummingbird	f
38	45	A	Platypus	f
39	45	B	Bat	f
40	45	C	Pangolin	t
41	45	D	Hummingbird	f
42	46	A	Platypus	t
43	46	B	Bat	f
44	46	C	Pangolin	f
45	46	D	Hummingbird	f
46	47	A	Yes	t
47	47	B	No	f
48	48	A	Yes	t
49	48	B	No	f
50	49	A	Platypus	f
51	49	B	Bat	t
52	49	C	Pangolin	f
53	49	D	Hummingbird	f
54	50	A	Platypus	f
55	50	B	Bat	f
56	50	C	Pangolin	f
57	50	D	Hummingbird	t
58	51	A	Platypus	f
59	51	B	Bat	f
60	51	C	Pangolin	t
61	51	D	Hummingbird	f
62	52	A	Platypus	f
63	52	B	Bat	t
64	52	C	Pangolin	f
65	52	D	Hummingbird	f
66	53	A	Platypus	f
67	53	B	Bat	t
68	53	C	Pangolin	f
69	53	D	Hummingbird	f
70	54	A	Platypus	f
71	54	B	Bat	t
72	54	C	Pangolin	f
73	54	D	Hummingbird	f
74	55	A	Platypus	f
75	55	B	Bat	t
76	55	C	Pangolin	f
77	55	D	Hummingbird	f
78	56	A	Platypus	f
79	56	B	Bat	t
80	56	C	Pangolin	f
81	56	D	Hummingbird	f
82	57	A	Platypus	f
83	57	B	Bat	t
84	57	C	Pangolin	f
85	57	D	Hummingbird	f
86	58	A	Platypus	f
87	58	B	Bat	t
88	58	C	Pangolin	f
89	58	D	Hummingbird	f
90	60	A	Test	t
91	60	B	yes	f
92	61	A	Yes	t
93	61	B	no	f
94	62	A	Platypus	f
95	62	B	Bat	t
96	62	C	Pangolin	f
97	62	D	Hummingbird	f
98	63	A	Platypus	f
99	63	B	Bat	f
100	63	C	Pangolin	t
101	63	D	Hummingbird	f
102	64	A	Platypus	f
103	64	B	Bat	t
104	64	C	Pangolin	f
105	64	D	Hummingbird	f
106	65	A	Platypus	t
107	65	B	Bat	f
108	65	C	Pangolin	f
109	65	D	Hummingbird	f
110	66	A	Platypus	f
111	66	B	Bat	t
112	66	C	Pangolin	f
113	66	D	Hummingbird	f
114	67	A	Platypus	f
115	67	B	Bat	t
116	67	C	Pangolin	f
117	67	D	Hummingbird	f
118	68	A	Platypus	t
119	68	B	Bat	f
120	68	C	Pangolin	f
121	68	D	Hummingbird	f
122	69	A	Platypus	t
123	69	B	Bat	f
124	69	C	Pangolin	f
125	69	D	Hummingbird	f
126	70	A	Platypus	f
127	70	B	Bat	t
128	70	C	Pangolin	f
129	70	D	Hummingbird	f
130	71	A	Platypus	f
131	71	B	Bat	t
132	71	C	Pangolin	f
133	71	D	Hummingbird	f
134	72	A	Platypus	f
135	72	B	Bat	t
136	72	C	Pangolin	f
137	72	D	Hummingbird	f
138	73	A	Platypus	f
139	73	B	Bat	t
140	73	C	Pangolin	f
141	73	D	Hummingbird	f
142	74	A	Platypus	f
143	74	B	Bat	t
144	74	C	Pangolin	f
145	74	D	Hummingbird	f
146	75	A	Platypus	t
147	75	B	Bat	f
148	75	C	Pangolin	f
149	75	D	Hummingbird	f
150	76	A	Platypus	f
151	76	B	Bat	f
152	76	C	Pangolin	t
153	76	D	Hummingbird	f
154	77	A	Platypus	f
155	77	B	Bat	f
156	77	C	Pangolin	f
157	77	D	Hummingbird	f
158	78	A	Platypus	f
159	78	B	Bat	t
160	78	C	Pangolin	f
161	78	D	Hummingbird	f
162	79	A	Platypus	t
163	79	B	Bat	f
164	79	C	Pangolin	f
165	79	D	Hummingbird	f
166	80	A	Platypus	f
167	80	B	Bat	t
168	80	C	Pangolin	f
169	80	D	Hummingbird	f
170	81	A	Platypus	f
171	81	B	Bat	t
172	81	C	Pangolin	f
173	81	D	Hummingbird	f
174	82	A	Platypus	f
175	82	B	Bat	t
176	82	C	Pangolin	f
177	82	D	Hummingbird	f
178	83	A	Platypus	f
179	83	B	Bat	t
180	83	C	Pangolin	f
181	83	D	Hummingbird	f
182	84	A	Platypus	t
183	84	B	Bat	f
184	84	C	Pangolin	f
185	84	D	Hummingbird	f
186	85	A	Platypus	t
187	85	B	Bat	f
188	85	C	Pangolin	f
189	85	D	Hummingbird	f
190	86	A	Platypus	f
191	86	B	Bat	t
192	86	C	Pangolin	f
193	86	D	Hummingbird	f
194	87	A	Platypus	f
195	87	B	Bat	t
196	87	C	Pangolin	f
197	87	D	Hummingbird	f
198	88	A	Platypus	f
199	88	B	Bat	t
200	88	C	Pangolin	f
201	88	D	Hummingbird	f
202	89	A	Platypus	f
203	89	B	Bat	t
204	89	C	Pangolin	f
205	89	D	Hummingbird	f
206	90	A	Platypus	f
207	90	B	Bat	f
208	90	C	Pangolin	f
209	90	D	Hummingbird	f
210	91	A	Platypus	f
211	91	B	Bat	t
212	91	C	Pangolin	f
213	91	D	Hummingbird	f
214	92	A	Platypus	f
215	92	B	Bat	f
216	92	C	Pangolin	t
217	92	D	Hummingbird	f
218	93	A	Platypus	f
219	93	B	Bat	f
220	93	C	Pangolin	t
221	93	D	Hummingbird	t
222	94	A	Platypus	f
223	94	B	Bat	f
224	94	C	Pangolin	t
225	94	D	Hummingbird	f
226	95	A	Platypus	f
227	95	B	Bat	f
228	95	C	Pangolin	t
229	95	D	Hummingbird	f
230	96	A	Platypus	f
231	96	B	Bat	f
232	96	C	Pangolin	t
233	96	D	Hummingbird	f
234	97	A	yes	t
235	97	B	no	f
236	98	A	Yes	f
237	98	B	No	t
238	98	C	maybe	f
\.


--
-- TOC entry 5130 (class 0 OID 16677)
-- Dependencies: 231
-- Data for Name: class_students; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.class_students (class_id, student_id) FROM stdin;
8	4
8	5
97	13
97	4
\.


--
-- TOC entry 5121 (class 0 OID 16498)
-- Dependencies: 222
-- Data for Name: classes; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.classes (class_id, teacher_id, class_code, status, created_at, ended_at) FROM stdin;
6	3	J41Q26	closed	2025-10-27 19:04:55.280469+02	2025-10-27 17:05:37.238649+02
7	3	Q5JUA4	closed	2025-10-27 17:08:57.131435+02	2025-10-27 17:08:51.750938+02
8	3	NY2ZOV	closed	2025-10-27 17:11:38.948448+02	2025-10-27 17:14:32.081299+02
9	3	OF3LM7	closed	2025-10-27 17:27:29.289267+02	2025-10-27 17:27:56.854292+02
11	3	DXZ6ME	closed	2025-10-27 17:43:04.087826+02	2025-10-27 17:43:23.087714+02
12	3	PVAZVD	closed	2025-10-27 17:44:11.188105+02	2025-10-27 17:44:26.282805+02
13	3	HW5HH0	closed	2025-10-27 17:44:59.141262+02	2025-10-27 17:45:32.010867+02
14	3	OQ1DKX	closed	2025-10-27 19:24:23.541277+02	2025-10-27 19:24:33.124479+02
15	3	KZ6QZ0	closed	2025-10-27 20:26:52.105448+02	2025-10-27 20:28:18.125611+02
24	3	KEPJ32	closed	2025-10-27 21:38:03.164258+02	2025-10-27 21:38:15.41658+02
28	3	I3W9XO	closed	2025-10-29 12:41:05.267821+02	2025-10-29 12:41:27.50132+02
32	3	YOM7VH	closed	2025-10-29 13:31:50.078587+02	2025-10-29 13:32:53.243199+02
33	3	IBA9N7	closed	2025-10-29 13:33:03.451939+02	2025-10-29 13:33:28.750114+02
34	3	604J64	closed	2025-10-29 13:33:29.847744+02	2025-10-29 13:33:32.689151+02
36	3	XSQH2W	closed	2025-10-30 22:00:08.0512+02	2025-10-30 22:01:10.133467+02
39	3	84PENS	closed	2025-10-30 22:10:13.975178+02	2025-10-30 22:10:30.03408+02
40	3	R95EK8	closed	2025-10-30 22:34:57.232516+02	2025-10-30 22:37:32.883604+02
44	3	1MJWZ8	closed	2025-10-30 23:51:54.041911+02	2025-10-30 23:53:46.932925+02
50	3	XYFDK8	closed	2025-11-04 21:16:11.081655+02	2025-11-04 21:17:32.856212+02
54	3	HNB4SI	closed	2025-11-04 22:02:06.267552+02	2025-11-04 22:02:48.735397+02
74	3	RTRGD1	closed	2025-11-06 22:29:21.436687+02	2025-11-06 22:30:19.91248+02
75	3	71WFRM	closed	2025-11-06 22:33:01.765776+02	2025-11-06 22:38:28.470128+02
84	3	436ZQP	closed	2025-11-07 00:05:10.83995+02	2025-11-07 00:06:44.216363+02
90	3	LQSNNP	closed	2025-11-10 00:26:37.107342+02	2025-11-10 00:29:33.249097+02
91	3	DNDLHH	closed	2025-11-10 00:35:49.967267+02	2025-11-10 00:37:12.115401+02
92	3	O0XRNN	closed	2025-11-10 09:29:15.070628+02	2025-11-10 09:31:36.17181+02
93	3	ERU4FD	closed	2025-11-10 09:31:43.532236+02	2025-11-10 09:34:07.640432+02
94	3	SQY9PG	closed	2025-11-10 09:38:25.803985+02	2025-11-10 09:51:10.353351+02
95	3	NUKBG3	closed	2026-02-03 19:42:02.467115+02	2026-02-03 19:44:26.95004+02
96	3	MXTXJI	closed	2026-02-03 20:02:07.354214+02	2026-02-03 20:03:50.705166+02
10	3	VXZ7QD	closed	2025-10-27 17:33:15.349446+02	2026-02-03 21:39:28.335681+02
16	3	4IZN4O	closed	2025-10-27 20:30:45.163952+02	2026-02-03 21:39:28.335681+02
17	3	XHYD64	closed	2025-10-27 20:55:37.235694+02	2026-02-03 21:39:28.335681+02
18	3	S8K11S	closed	2025-10-27 21:11:25.025104+02	2026-02-03 21:39:28.335681+02
19	3	A8RDXC	closed	2025-10-27 21:15:55.485136+02	2026-02-03 21:39:28.335681+02
20	3	AVP9O5	closed	2025-10-27 21:19:09.287878+02	2026-02-03 21:39:28.335681+02
21	3	BDB2A7	closed	2025-10-27 21:21:44.11661+02	2026-02-03 21:39:28.335681+02
22	3	CLGCI8	closed	2025-10-27 21:28:05.31385+02	2026-02-03 21:39:28.335681+02
23	3	WYKPY3	closed	2025-10-27 21:31:07.499427+02	2026-02-03 21:39:28.335681+02
25	3	MA4SGC	closed	2025-10-27 21:38:16.496799+02	2026-02-03 21:39:28.335681+02
26	3	9NFPJ2	closed	2025-10-27 21:44:58.180289+02	2026-02-03 21:39:28.335681+02
27	3	U4VAGI	closed	2025-10-27 21:53:19.146173+02	2026-02-03 21:39:28.335681+02
29	3	O1N71M	closed	2025-10-29 12:46:51.478322+02	2026-02-03 21:39:28.335681+02
30	3	AQR437	closed	2025-10-29 13:20:01.708084+02	2026-02-03 21:39:28.335681+02
31	3	UHQM1L	closed	2025-10-29 13:23:25.823809+02	2026-02-03 21:39:28.335681+02
35	3	RH3QA2	closed	2025-10-29 13:35:50.395981+02	2026-02-03 21:39:28.335681+02
37	3	UYFFRS	closed	2025-10-30 22:02:49.423431+02	2026-02-03 21:39:28.335681+02
38	3	9THR5F	closed	2025-10-30 22:06:04.635381+02	2026-02-03 21:39:28.335681+02
41	3	8T4836	closed	2025-10-30 22:38:30.25906+02	2026-02-03 21:39:28.335681+02
42	3	JIIDEM	closed	2025-10-30 23:25:41.638624+02	2026-02-03 21:39:28.335681+02
43	3	8G4AWH	closed	2025-10-30 23:36:06.456412+02	2026-02-03 21:39:28.335681+02
45	3	TUWRSH	closed	2025-11-04 13:31:53.372065+02	2026-02-03 21:39:28.335681+02
46	3	ZVJWQB	closed	2025-11-04 18:38:59.889196+02	2026-02-03 21:39:28.335681+02
47	3	6NK0DK	closed	2025-11-04 21:04:01.390433+02	2026-02-03 21:39:28.335681+02
48	3	PODGCG	closed	2025-11-04 21:08:15.743189+02	2026-02-03 21:39:28.335681+02
49	3	5WG0TT	closed	2025-11-04 21:13:06.513195+02	2026-02-03 21:39:28.335681+02
51	3	ZR9Y47	closed	2025-11-04 21:17:34.151818+02	2026-02-03 21:39:28.335681+02
52	3	Q8KTMW	closed	2025-11-04 21:27:13.043983+02	2026-02-03 21:39:28.335681+02
53	3	4TKZDY	closed	2025-11-04 21:52:34.705739+02	2026-02-03 21:39:28.335681+02
55	3	WKIXHM	closed	2025-11-05 14:34:41.034054+02	2026-02-03 21:39:28.335681+02
56	3	JXOB3X	closed	2025-11-05 17:06:27.547773+02	2026-02-03 21:39:28.335681+02
57	3	ZVQQE1	closed	2025-11-05 17:19:16.454112+02	2026-02-03 21:39:28.335681+02
58	3	RYN0RT	closed	2025-11-06 19:35:58.588233+02	2026-02-03 21:39:28.335681+02
59	3	X973DI	closed	2025-11-06 19:44:34.77747+02	2026-02-03 21:39:28.335681+02
60	3	2OS99A	closed	2025-11-06 19:52:01.755491+02	2026-02-03 21:39:28.335681+02
61	3	6N9HTH	closed	2025-11-06 19:53:28.210012+02	2026-02-03 21:39:28.335681+02
62	3	I74H5J	closed	2025-11-06 19:55:56.795798+02	2026-02-03 21:39:28.335681+02
63	3	84E4WP	closed	2025-11-06 20:09:22.944519+02	2026-02-03 21:39:28.335681+02
64	3	CIYE4W	closed	2025-11-06 20:17:00.36382+02	2026-02-03 21:39:28.335681+02
65	3	DT8NGB	closed	2025-11-06 20:22:01.834975+02	2026-02-03 21:39:28.335681+02
66	3	YDNT8F	closed	2025-11-06 20:30:56.183653+02	2026-02-03 21:39:28.335681+02
67	3	4M276C	closed	2025-11-06 20:39:02.507804+02	2026-02-03 21:39:28.335681+02
68	3	J4ZVSH	closed	2025-11-06 22:05:38.535852+02	2026-02-03 21:39:28.335681+02
69	3	34329S	closed	2025-11-06 22:08:18.344526+02	2026-02-03 21:39:28.335681+02
70	3	AMNDB6	closed	2025-11-06 22:11:45.371506+02	2026-02-03 21:39:28.335681+02
71	3	ZP8IU3	closed	2025-11-06 22:15:51.218413+02	2026-02-03 21:39:28.335681+02
72	3	CCGDES	closed	2025-11-06 22:20:26.303948+02	2026-02-03 21:39:28.335681+02
73	3	W1UR9Q	closed	2025-11-06 22:25:54.66797+02	2026-02-03 21:39:28.335681+02
76	3	Y0TWIM	closed	2025-11-06 22:45:56.103512+02	2026-02-03 21:39:28.335681+02
77	3	MQ84LN	closed	2025-11-06 22:52:15.327479+02	2026-02-03 21:39:28.335681+02
78	3	3BP7R8	closed	2025-11-06 23:10:30.429561+02	2026-02-03 21:39:28.335681+02
79	3	AHAD0H	closed	2025-11-06 23:16:50.771522+02	2026-02-03 21:39:28.335681+02
80	3	7T0EJU	closed	2025-11-06 23:26:03.765337+02	2026-02-03 21:39:28.335681+02
81	3	L1TN22	closed	2025-11-06 23:33:21.115214+02	2026-02-03 21:39:28.335681+02
82	3	9Y4KHQ	closed	2025-11-06 23:49:39.232574+02	2026-02-03 21:39:28.335681+02
83	3	7JMTYK	closed	2025-11-07 00:00:18.03716+02	2026-02-03 21:39:28.335681+02
85	3	8W88V2	closed	2025-11-07 00:11:39.058386+02	2026-02-03 21:39:28.335681+02
86	3	OXG6XZ	closed	2025-11-07 00:17:05.569049+02	2026-02-03 21:39:28.335681+02
87	3	X67O5T	closed	2025-11-07 00:20:23.047626+02	2026-02-03 21:39:28.335681+02
88	3	70JMUL	closed	2025-11-07 00:23:45.886822+02	2026-02-03 21:39:28.335681+02
89	3	B1JF21	closed	2025-11-07 00:26:20.50075+02	2026-02-03 21:39:28.335681+02
97	3	XDCJXQ	closed	2026-02-03 21:41:02.38243+02	2026-02-03 21:44:11.919766+02
\.


--
-- TOC entry 5134 (class 0 OID 16733)
-- Dependencies: 235
-- Data for Name: question_runs; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.question_runs (run_id, slide_id, class_id, started_at, closed_at, duration_seconds, total_responses, status) FROM stdin;
1	47	45	2025-11-04 13:34:57.893139	2025-11-04 13:40:20.76554	322	0	closed
2	47	45	2025-11-04 13:40:45.060661	2025-11-04 13:41:22.689997	37	1	closed
3	47	45	2025-11-04 13:41:30.897238	2025-11-04 13:42:11.802743	40	0	closed
4	47	45	2025-11-04 13:42:38.244159	2025-11-04 13:43:32.090465	53	1	closed
43	85	83	2025-11-07 00:00:46.709452	2025-11-07 00:02:16.462273	89	1	closed
5	48	46	2025-11-04 18:41:17.666841	2025-11-04 18:42:46.581125	88	2	closed
44	85	83	2025-11-07 00:02:25.114379	2025-11-07 00:02:31.708408	6	0	closed
6	49	47	2025-11-04 21:04:48.703368	2025-11-04 21:05:38.506216	49	1	closed
7	50	48	2025-11-04 21:08:31.218551	\N	\N	0	open
8	51	49	2025-11-04 21:13:14.422143	\N	\N	0	open
9	52	50	2025-11-04 21:16:23.962316	\N	\N	0	open
10	53	51	2025-11-04 21:17:45.40517	2025-11-04 21:18:02.754104	17	0	closed
11	54	52	2025-11-04 21:27:28.179469	2025-11-04 21:28:44.165854	75	0	closed
12	55	53	2025-11-04 21:52:54.255689	2025-11-04 21:54:09.157979	74	0	closed
13	56	54	2025-11-04 22:02:20.579383	2025-11-04 22:02:27.392129	6	0	closed
14	57	55	2025-11-05 14:34:55.969172	2025-11-05 14:35:30.830465	34	0	closed
15	57	55	2025-11-05 14:51:29.47539	2025-11-05 14:52:46.880778	77	2	closed
45	86	84	2025-11-07 00:05:46.294298	2025-11-07 00:06:36.212799	49	1	closed
16	58	56	2025-11-05 17:07:05.223496	2025-11-05 17:08:15.526914	70	1	closed
17	58	56	2025-11-05 17:08:15.526914	2025-11-05 17:09:00.587625	45	0	closed
18	58	56	2025-11-05 17:09:00.600626	\N	\N	1	open
19	59	57	2025-11-05 17:20:45.333704	2025-11-05 17:20:59.856026	14	0	closed
20	59	57	2025-11-05 17:20:59.856026	\N	\N	0	open
21	65	63	2025-11-06 20:09:39.17645	2025-11-06 20:09:43.498366	4	0	closed
22	65	63	2025-11-06 20:09:54.027921	2025-11-06 20:09:56.890906	2	0	closed
23	66	64	2025-11-06 20:17:21.345187	2025-11-06 20:17:43.940632	22	0	closed
24	66	64	2025-11-06 20:17:43.948045	\N	\N	0	open
25	68	66	2025-11-06 20:31:02.786424	2025-11-06 20:31:06.674994	3	0	closed
26	72	70	2025-11-06 22:11:59.957622	\N	\N	0	open
27	74	72	2025-11-06 22:21:29.77049	2025-11-06 22:21:38.899601	9	0	closed
28	74	72	2025-11-06 22:21:38.905356	\N	\N	0	open
29	77	75	2025-11-06 22:33:19.568091	2025-11-06 22:33:46.884186	27	0	closed
30	77	75	2025-11-06 22:33:46.884186	2025-11-06 22:36:02.01413	135	0	closed
46	87	85	2025-11-07 00:12:07.029219	\N	\N	0	open
31	77	75	2025-11-06 22:36:02.01413	2025-11-06 22:37:37.301249	95	2	closed
32	77	75	2025-11-06 22:38:19.939237	\N	\N	0	open
47	88	86	2025-11-07 00:17:35.560676	2025-11-07 00:17:39.835151	4	0	closed
33	78	76	2025-11-06 22:46:16.079022	2025-11-06 22:47:12.004397	55	1	closed
48	89	87	2025-11-07 00:22:14.462313	2025-11-07 00:22:31.502305	17	0	closed
34	79	77	2025-11-06 22:52:35.150709	2025-11-06 22:53:30.332585	55	2	closed
35	79	77	2025-11-06 22:54:13.972515	2025-11-06 22:54:36.098281	22	1	closed
36	79	77	2025-11-06 22:58:06.974919	2025-11-06 22:58:11.936963	4	0	closed
37	79	77	2025-11-06 22:58:56.699228	2025-11-06 23:00:25.058037	88	2	closed
49	91	89	2025-11-07 00:26:33.075178	2025-11-07 00:27:24.855504	51	2	closed
38	80	78	2025-11-06 23:10:45.702299	2025-11-06 23:11:37.49759	51	1	closed
39	81	79	2025-11-06 23:17:06.248468	2025-11-06 23:18:24.006464	77	1	closed
40	82	80	2025-11-06 23:26:24.829301	2025-11-06 23:27:36.142944	71	2	closed
50	92	90	2025-11-10 00:27:35.843163	2025-11-10 00:28:47.750933	71	2	closed
41	83	81	2025-11-06 23:33:29.985788	2025-11-06 23:34:28.120435	58	1	closed
42	84	82	2025-11-06 23:50:09.183133	2025-11-06 23:51:04.353697	55	1	closed
51	93	91	2025-11-10 00:36:35.812294	2025-11-10 00:36:59.79722	23	1	closed
52	94	92	2025-11-10 09:30:01.539695	2025-11-10 09:31:00.11792	58	2	closed
53	95	93	2025-11-10 09:32:23.993341	2025-11-10 09:33:09.766049	45	2	closed
54	96	94	2025-11-10 09:39:14.850709	2025-11-10 09:40:02.828281	47	2	closed
55	97	95	2026-02-03 19:42:32.981047	2026-02-03 19:43:01.068	28	0	closed
56	97	95	2026-02-03 19:43:01.081586	2026-02-03 19:43:30.435222	29	1	closed
57	98	97	2026-02-03 21:41:34.094206	2026-02-03 21:43:44.507493	130	2	closed
\.


--
-- TOC entry 5129 (class 0 OID 16667)
-- Dependencies: 230
-- Data for Name: quizzes; Type: TABLE DATA; Schema: public; Owner: classpoint_user
--

COPY public.quizzes (id, owner_id, class_code, question, options, correct_index, allow_multiple, has_correct_answer, created_at) FROM stdin;
\.


--
-- TOC entry 5127 (class 0 OID 16556)
-- Dependencies: 228
-- Data for Name: responses; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.responses (response_id, slide_id, class_id, student_id, choice_id, short_answer, submitted_at) FROM stdin;
\.


--
-- TOC entry 5136 (class 0 OID 16758)
-- Dependencies: 237
-- Data for Name: run_responses; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.run_responses (run_response_id, run_id, student_id, choice_id, short_answer, submitted_at) FROM stdin;
47	57	13	236	\N	2026-02-03 21:41:54.337483
48	57	4	237	\N	2026-02-03 21:43:36.022413
\.


--
-- TOC entry 5132 (class 0 OID 16707)
-- Dependencies: 233
-- Data for Name: run_submissions; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.run_submissions (submission_id, run_id, student_id, submitted_at) FROM stdin;
38	57	13	2026-02-03 21:41:54.337483
39	57	4	2026-02-03 21:43:36.022413
\.


--
-- TOC entry 5123 (class 0 OID 16519)
-- Dependencies: 224
-- Data for Name: slides; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.slides (slide_id, class_id, slide_number, question_text, question_type, num_choices, allow_multiple, has_correct_answer, correct_choices, created_at) FROM stdin;
3	15	1	test	multiple_choice	4	t	t	B,C	2025-10-27 20:26:54.320812
6	16	2	Whats your name?	multiple_choice	2	f	t	A	2025-10-27 20:30:47.144608
7	16	2	Whats your name?	short_answer	2	f	t	A	2025-10-27 20:31:46.610892
8	16	2	Whats your name?	short_answer	2	f	f	\N	2025-10-27 20:31:59.795009
11	17	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	A	2025-10-27 20:59:54.769493
25	25	1	Which of the following is/are NOT mammals?	multiple_choice	0	t	t	A,B	2025-10-27 21:38:18.852159
26	25	1	Which of the following is/are NOT mammals?	multiple_choice	0	t	t	D	2025-10-27 21:39:00.371305
28	26	1	Which of the following is/are NOT mammals?	multiple_choice	0	t	t	C	2025-10-27 21:45:00.063751
29	27	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	B	2025-10-27 21:53:24.306706
30	28	1	Recorded Future — Cyber Threat Intelligence (CTI) Platform	multiple_choice	4	f	t	A	2025-10-29 12:41:14.945174
31	29	1	Recorded Future — Cyber Threat Intelligence (CTI) Platform	multiple_choice	3	f	t		2025-10-29 13:11:26.70849
35	31	1	test	multiple_choice	2	f	t	A	2025-10-29 13:26:10.288353
36	32	1	test	multiple_choice	2	f	t	A	2025-10-29 13:32:05.363767
37	35	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	A	2025-10-29 13:35:55.70366
39	36	1	Are u okay?	multiple_choice	3	f	t	A	2025-10-30 22:00:10.640538
40	38	1	test	true_false	2	f	t	A	2025-10-30 22:06:07.210296
42	39	1		multiple_choice	3	t	t	B	2025-10-30 22:10:18.887718
43	40	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	A	2025-10-30 22:35:22.400225
44	42	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	B	2025-10-30 23:25:43.331744
45	43	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	C	2025-10-30 23:36:08.278923
46	44	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	A	2025-10-30 23:51:56.273601
47	45	1	test	true_false	2	f	t	A	2025-11-04 13:31:55.483447
48	46	1	Are u okay?	true_false	2	f	t	A	2025-11-04 18:39:04.986897
49	47	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	B	2025-11-04 21:04:11.200708
50	48	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	D	2025-11-04 21:08:24.232175
51	49	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	C	2025-11-04 21:13:08.93206
52	50	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	B	2025-11-04 21:16:18.345024
53	51	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	B	2025-11-04 21:17:37.565943
54	52	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	B	2025-11-04 21:27:21.710951
55	53	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	B	2025-11-04 21:52:45.999662
56	54	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	B	2025-11-04 22:02:14.183225
57	55	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	B	2025-11-05 14:34:49.267651
58	56	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	B	2025-11-05 17:06:38.936
59	57	1		multiple_choice	4	t	f	\N	2025-11-05 17:19:55.658857
60	58	1	test	multiple_choice	2	t	t	A	2025-11-06 19:36:00.298318
61	59	1	hello	multiple_choice	2	f	t	A	2025-11-06 19:44:36.537049
62	60	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	B	2025-11-06 19:52:03.548007
63	61	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	C	2025-11-06 19:53:29.883
64	62	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	B	2025-11-06 19:56:04.247352
65	63	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	A	2025-11-06 20:09:30.814987
66	64	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	B	2025-11-06 20:17:08.34078
67	65	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	B	2025-11-06 20:22:11.103506
68	66	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	A	2025-11-06 20:30:57.685487
69	67	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	A	2025-11-06 20:39:09.778629
70	68	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	B	2025-11-06 22:05:47.119044
71	69	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	B	2025-11-06 22:08:25.165701
72	70	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	B	2025-11-06 22:11:51.919394
73	71	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	B	2025-11-06 22:15:59.064067
74	72	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	B	2025-11-06 22:21:25.78667
75	73	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	A	2025-11-06 22:26:02.630841
76	74	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	C	2025-11-06 22:29:28.196122
77	75	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t		2025-11-06 22:33:11.08871
78	76	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	B	2025-11-06 22:46:06.372051
79	77	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	A	2025-11-06 22:52:23.621226
80	78	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	B	2025-11-06 23:10:37.836423
81	79	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	B	2025-11-06 23:16:58.437706
82	80	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	B	2025-11-06 23:26:15.176719
83	81	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	B	2025-11-06 23:33:22.777907
84	82	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	A	2025-11-06 23:49:47.80547
85	83	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	A	2025-11-07 00:00:25.801786
86	84	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	B	2025-11-07 00:05:30.093472
87	85	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	B	2025-11-07 00:11:57.266265
88	86	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	B	2025-11-07 00:17:18.028238
89	87	1	Which of the following is/are NOT mammals?	multiple_choice	4	t	t	B	2025-11-07 00:22:07.893281
90	88	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t		2025-11-07 00:24:27.048051
91	89	1	Which of the following is/are NOT mammals?	multiple_choice	4	f	t	B	2025-11-07 00:26:22.449264
92	90	1		multiple_choice	4	f	t	C	2025-11-10 00:27:08.027219
93	91	1		multiple_choice	4	t	t	C,D	2025-11-10 00:36:05.194287
94	92	1		multiple_choice	4	f	t	C	2025-11-10 09:29:30.306442
95	93	1		multiple_choice	4	f	t	C	2025-11-10 09:32:01.517865
96	94	1		multiple_choice	4	f	t	C	2025-11-10 09:38:58.127787
97	95	1	test	multiple_choice	2	f	t	A	2026-02-03 19:42:04.712418
98	97	1	test	multiple_choice	3	f	t	B	2026-02-03 21:41:27.500375
\.


--
-- TOC entry 5119 (class 0 OID 16448)
-- Dependencies: 220
-- Data for Name: users; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.users (id, email, password_hash, fullname, created_at, role) FROM stdin;
4	melissa@example.com	scrypt:32768:8:1$5RVq1Xwk0FNdWRkK$93266e1321ce6f879d3ba921f2227377defef8be57195b70cddf79b481dcda5baa64d0f9d52cac8f624b301583ffa9d5cd40fae3bf986419b1a95afa9538ad35	Melissa El Husseini	2025-10-27 16:27:53.096368	student
3	melissa@hotmail.com	scrypt:32768:8:1$5RVq1Xwk0FNdWRkK$93266e1321ce6f879d3ba921f2227377defef8be57195b70cddf79b481dcda5baa64d0f9d52cac8f624b301583ffa9d5cd40fae3bf986419b1a95afa9538ad35	melissa el husseini	2025-10-21 13:39:45.607572	teacher
13	alaa@school.edu.lb	scrypt:32768:8:1$45w3ZsrcZ6vBEqVb$9c7a2ee953707ec6fa21a6fca3ba72413022be0f978dbbd9ec9784cf7ab963c511cfad9095bc60a47781302b8b86ae597473ef7dbc0578b5ae151c400ca844ae	Alaa Bayram	2026-02-03 21:32:34.355339	student
5	test@school.edu.lb	scrypt:32768:8:1$Zh3v7Cbpit8q01Lp$2055fabebc8239adc4c70a6e10320d0c34c10cf22e2e582e5074054af583545affc49f87bb41e258178048ca1dcf4db6388ea9aa6fd6b69a4346e75ee6267f54	Test User	2025-10-27 16:27:53.096368	student
\.


--
-- TOC entry 5166 (class 0 OID 0)
-- Dependencies: 225
-- Name: choices_choice_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.choices_choice_id_seq', 238, true);


--
-- TOC entry 5167 (class 0 OID 0)
-- Dependencies: 221
-- Name: classes_class_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.classes_class_id_seq', 97, true);


--
-- TOC entry 5168 (class 0 OID 0)
-- Dependencies: 234
-- Name: question_runs_run_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.question_runs_run_id_seq', 57, true);


--
-- TOC entry 5169 (class 0 OID 0)
-- Dependencies: 229
-- Name: quizzes_id_seq; Type: SEQUENCE SET; Schema: public; Owner: classpoint_user
--

SELECT pg_catalog.setval('public.quizzes_id_seq', 1, false);


--
-- TOC entry 5170 (class 0 OID 0)
-- Dependencies: 227
-- Name: responses_response_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.responses_response_id_seq', 1, false);


--
-- TOC entry 5171 (class 0 OID 0)
-- Dependencies: 236
-- Name: run_responses_run_response_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.run_responses_run_response_id_seq', 48, true);


--
-- TOC entry 5172 (class 0 OID 0)
-- Dependencies: 232
-- Name: run_submissions_submission_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.run_submissions_submission_id_seq', 39, true);


--
-- TOC entry 5173 (class 0 OID 0)
-- Dependencies: 223
-- Name: slides_slide_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.slides_slide_id_seq', 98, true);


--
-- TOC entry 5174 (class 0 OID 0)
-- Dependencies: 219
-- Name: users_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.users_id_seq', 14, true);


--
-- TOC entry 4940 (class 2606 OID 16549)
-- Name: choices choices_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.choices
    ADD CONSTRAINT choices_pkey PRIMARY KEY (choice_id);


--
-- TOC entry 4946 (class 2606 OID 16683)
-- Name: class_students class_students_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.class_students
    ADD CONSTRAINT class_students_pkey PRIMARY KEY (class_id, student_id);


--
-- TOC entry 4934 (class 2606 OID 16512)
-- Name: classes classes_class_code_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.classes
    ADD CONSTRAINT classes_class_code_key UNIQUE (class_code);


--
-- TOC entry 4936 (class 2606 OID 16510)
-- Name: classes classes_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.classes
    ADD CONSTRAINT classes_pkey PRIMARY KEY (class_id);


--
-- TOC entry 4951 (class 2606 OID 16746)
-- Name: question_runs question_runs_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.question_runs
    ADD CONSTRAINT question_runs_pkey PRIMARY KEY (run_id);


--
-- TOC entry 4944 (class 2606 OID 16676)
-- Name: quizzes quizzes_pkey; Type: CONSTRAINT; Schema: public; Owner: classpoint_user
--

ALTER TABLE ONLY public.quizzes
    ADD CONSTRAINT quizzes_pkey PRIMARY KEY (id);


--
-- TOC entry 4942 (class 2606 OID 16568)
-- Name: responses responses_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.responses
    ADD CONSTRAINT responses_pkey PRIMARY KEY (response_id);


--
-- TOC entry 4953 (class 2606 OID 16769)
-- Name: run_responses run_responses_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.run_responses
    ADD CONSTRAINT run_responses_pkey PRIMARY KEY (run_response_id);


--
-- TOC entry 4949 (class 2606 OID 16716)
-- Name: run_submissions run_submissions_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.run_submissions
    ADD CONSTRAINT run_submissions_pkey PRIMARY KEY (submission_id);


--
-- TOC entry 4938 (class 2606 OID 16532)
-- Name: slides slides_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.slides
    ADD CONSTRAINT slides_pkey PRIMARY KEY (slide_id);


--
-- TOC entry 4955 (class 2606 OID 16792)
-- Name: run_responses unique_student_run_choice; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.run_responses
    ADD CONSTRAINT unique_student_run_choice UNIQUE (run_id, student_id, choice_id);


--
-- TOC entry 4930 (class 2606 OID 16461)
-- Name: users users_email_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT users_email_key UNIQUE (email);


--
-- TOC entry 4932 (class 2606 OID 16459)
-- Name: users users_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT users_pkey PRIMARY KEY (id);


--
-- TOC entry 4947 (class 1259 OID 16793)
-- Name: idx_run_submissions_run_student; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_run_submissions_run_student ON public.run_submissions USING btree (run_id, student_id);


--
-- TOC entry 4958 (class 2606 OID 16550)
-- Name: choices choices_slide_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.choices
    ADD CONSTRAINT choices_slide_id_fkey FOREIGN KEY (slide_id) REFERENCES public.slides(slide_id) ON DELETE CASCADE;


--
-- TOC entry 4963 (class 2606 OID 16684)
-- Name: class_students class_students_class_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.class_students
    ADD CONSTRAINT class_students_class_id_fkey FOREIGN KEY (class_id) REFERENCES public.classes(class_id) ON DELETE CASCADE;


--
-- TOC entry 4964 (class 2606 OID 16689)
-- Name: class_students class_students_student_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.class_students
    ADD CONSTRAINT class_students_student_id_fkey FOREIGN KEY (student_id) REFERENCES public.users(id) ON DELETE CASCADE;


--
-- TOC entry 4956 (class 2606 OID 16513)
-- Name: classes classes_teacher_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.classes
    ADD CONSTRAINT classes_teacher_id_fkey FOREIGN KEY (teacher_id) REFERENCES public.users(id) ON DELETE CASCADE;


--
-- TOC entry 4966 (class 2606 OID 16752)
-- Name: question_runs question_runs_class_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.question_runs
    ADD CONSTRAINT question_runs_class_id_fkey FOREIGN KEY (class_id) REFERENCES public.classes(class_id) ON DELETE CASCADE;


--
-- TOC entry 4967 (class 2606 OID 16747)
-- Name: question_runs question_runs_slide_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.question_runs
    ADD CONSTRAINT question_runs_slide_id_fkey FOREIGN KEY (slide_id) REFERENCES public.slides(slide_id) ON DELETE CASCADE;


--
-- TOC entry 4959 (class 2606 OID 16584)
-- Name: responses responses_choice_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.responses
    ADD CONSTRAINT responses_choice_id_fkey FOREIGN KEY (choice_id) REFERENCES public.choices(choice_id);


--
-- TOC entry 4960 (class 2606 OID 16574)
-- Name: responses responses_class_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.responses
    ADD CONSTRAINT responses_class_id_fkey FOREIGN KEY (class_id) REFERENCES public.classes(class_id) ON DELETE CASCADE;


--
-- TOC entry 4961 (class 2606 OID 16569)
-- Name: responses responses_slide_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.responses
    ADD CONSTRAINT responses_slide_id_fkey FOREIGN KEY (slide_id) REFERENCES public.slides(slide_id) ON DELETE CASCADE;


--
-- TOC entry 4962 (class 2606 OID 16579)
-- Name: responses responses_student_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.responses
    ADD CONSTRAINT responses_student_id_fkey FOREIGN KEY (student_id) REFERENCES public.users(id) ON DELETE CASCADE;


--
-- TOC entry 4968 (class 2606 OID 16782)
-- Name: run_responses run_responses_choice_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.run_responses
    ADD CONSTRAINT run_responses_choice_id_fkey FOREIGN KEY (choice_id) REFERENCES public.choices(choice_id);


--
-- TOC entry 4969 (class 2606 OID 16772)
-- Name: run_responses run_responses_run_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.run_responses
    ADD CONSTRAINT run_responses_run_id_fkey FOREIGN KEY (run_id) REFERENCES public.question_runs(run_id) ON DELETE CASCADE;


--
-- TOC entry 4970 (class 2606 OID 16777)
-- Name: run_responses run_responses_student_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.run_responses
    ADD CONSTRAINT run_responses_student_id_fkey FOREIGN KEY (student_id) REFERENCES public.users(id) ON DELETE CASCADE;


--
-- TOC entry 4965 (class 2606 OID 16722)
-- Name: run_submissions run_submissions_student_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.run_submissions
    ADD CONSTRAINT run_submissions_student_id_fkey FOREIGN KEY (student_id) REFERENCES public.users(id) ON DELETE CASCADE;


--
-- TOC entry 4957 (class 2606 OID 16533)
-- Name: slides slides_class_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.slides
    ADD CONSTRAINT slides_class_id_fkey FOREIGN KEY (class_id) REFERENCES public.classes(class_id) ON DELETE CASCADE;


--
-- TOC entry 5142 (class 0 OID 0)
-- Dependencies: 5
-- Name: SCHEMA public; Type: ACL; Schema: -; Owner: pg_database_owner
--

GRANT CREATE ON SCHEMA public TO classpoint_user;


--
-- TOC entry 5143 (class 0 OID 0)
-- Dependencies: 226
-- Name: TABLE choices; Type: ACL; Schema: public; Owner: postgres
--

GRANT SELECT,INSERT,DELETE,UPDATE ON TABLE public.choices TO classpoint_user;


--
-- TOC entry 5145 (class 0 OID 0)
-- Dependencies: 225
-- Name: SEQUENCE choices_choice_id_seq; Type: ACL; Schema: public; Owner: postgres
--

GRANT ALL ON SEQUENCE public.choices_choice_id_seq TO classpoint_user;


--
-- TOC entry 5146 (class 0 OID 0)
-- Dependencies: 231
-- Name: TABLE class_students; Type: ACL; Schema: public; Owner: postgres
--

GRANT ALL ON TABLE public.class_students TO classpoint_user;


--
-- TOC entry 5147 (class 0 OID 0)
-- Dependencies: 222
-- Name: TABLE classes; Type: ACL; Schema: public; Owner: postgres
--

GRANT SELECT,INSERT,DELETE,UPDATE ON TABLE public.classes TO classpoint_user;


--
-- TOC entry 5149 (class 0 OID 0)
-- Dependencies: 221
-- Name: SEQUENCE classes_class_id_seq; Type: ACL; Schema: public; Owner: postgres
--

GRANT ALL ON SEQUENCE public.classes_class_id_seq TO classpoint_user;


--
-- TOC entry 5150 (class 0 OID 0)
-- Dependencies: 235
-- Name: TABLE question_runs; Type: ACL; Schema: public; Owner: postgres
--

GRANT ALL ON TABLE public.question_runs TO classpoint_user;


--
-- TOC entry 5153 (class 0 OID 0)
-- Dependencies: 228
-- Name: TABLE responses; Type: ACL; Schema: public; Owner: postgres
--

GRANT SELECT,INSERT,DELETE,UPDATE ON TABLE public.responses TO classpoint_user;


--
-- TOC entry 5155 (class 0 OID 0)
-- Dependencies: 227
-- Name: SEQUENCE responses_response_id_seq; Type: ACL; Schema: public; Owner: postgres
--

GRANT ALL ON SEQUENCE public.responses_response_id_seq TO classpoint_user;


--
-- TOC entry 5156 (class 0 OID 0)
-- Dependencies: 237
-- Name: TABLE run_responses; Type: ACL; Schema: public; Owner: postgres
--

GRANT ALL ON TABLE public.run_responses TO classpoint_user;


--
-- TOC entry 5158 (class 0 OID 0)
-- Dependencies: 233
-- Name: TABLE run_submissions; Type: ACL; Schema: public; Owner: postgres
--

GRANT ALL ON TABLE public.run_submissions TO classpoint_user;


--
-- TOC entry 5160 (class 0 OID 0)
-- Dependencies: 224
-- Name: TABLE slides; Type: ACL; Schema: public; Owner: postgres
--

GRANT ALL ON TABLE public.slides TO classpoint_user;


--
-- TOC entry 5162 (class 0 OID 0)
-- Dependencies: 223
-- Name: SEQUENCE slides_slide_id_seq; Type: ACL; Schema: public; Owner: postgres
--

GRANT ALL ON SEQUENCE public.slides_slide_id_seq TO classpoint_user;


--
-- TOC entry 5163 (class 0 OID 0)
-- Dependencies: 220
-- Name: TABLE users; Type: ACL; Schema: public; Owner: postgres
--

GRANT ALL ON TABLE public.users TO classpoint_user;


--
-- TOC entry 5165 (class 0 OID 0)
-- Dependencies: 219
-- Name: SEQUENCE users_id_seq; Type: ACL; Schema: public; Owner: postgres
--

GRANT ALL ON SEQUENCE public.users_id_seq TO classpoint_user;


--
-- TOC entry 2096 (class 826 OID 16694)
-- Name: DEFAULT PRIVILEGES FOR TABLES; Type: DEFAULT ACL; Schema: public; Owner: postgres
--

ALTER DEFAULT PRIVILEGES FOR ROLE postgres IN SCHEMA public GRANT ALL ON TABLES TO classpoint_user;


-- Completed on 2026-02-03 21:48:45

--
-- PostgreSQL database dump complete
--

\unrestrict Ov0pdIsnMYsT5uYJlRfE1da5UL9mmUbFTnbMAkhGpHld18GOc2ncr4bR9401gvo

