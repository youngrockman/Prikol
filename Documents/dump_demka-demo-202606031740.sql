--
-- PostgreSQL database dump
--

-- Dumped from database version 15.6
-- Dumped by pg_dump version 15.6

-- Started on 2026-06-03 17:40:43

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
-- TOC entry 13 (class 2615 OID 39432)
-- Name: public9; Type: SCHEMA; Schema: -; Owner: postgres
--

CREATE SCHEMA public9;


ALTER SCHEMA public9 OWNER TO postgres;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 369 (class 1259 OID 39475)
-- Name: categories; Type: TABLE; Schema: public9; Owner: postgres
--

CREATE TABLE public9.categories (
    category_id integer NOT NULL,
    category_name text
);


ALTER TABLE public9.categories OWNER TO postgres;

--
-- TOC entry 368 (class 1259 OID 39474)
-- Name: categories_category_id_seq; Type: SEQUENCE; Schema: public9; Owner: postgres
--

CREATE SEQUENCE public9.categories_category_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public9.categories_category_id_seq OWNER TO postgres;

--
-- TOC entry 3625 (class 0 OID 0)
-- Dependencies: 368
-- Name: categories_category_id_seq; Type: SEQUENCE OWNED BY; Schema: public9; Owner: postgres
--

ALTER SEQUENCE public9.categories_category_id_seq OWNED BY public9.categories.category_id;


--
-- TOC entry 371 (class 1259 OID 39484)
-- Name: deliverypoints; Type: TABLE; Schema: public9; Owner: postgres
--

CREATE TABLE public9.deliverypoints (
    point_id integer NOT NULL,
    point_name text
);


ALTER TABLE public9.deliverypoints OWNER TO postgres;

--
-- TOC entry 370 (class 1259 OID 39483)
-- Name: deliverypoints_point_id_seq; Type: SEQUENCE; Schema: public9; Owner: postgres
--

CREATE SEQUENCE public9.deliverypoints_point_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public9.deliverypoints_point_id_seq OWNER TO postgres;

--
-- TOC entry 3626 (class 0 OID 0)
-- Dependencies: 370
-- Name: deliverypoints_point_id_seq; Type: SEQUENCE OWNED BY; Schema: public9; Owner: postgres
--

ALTER SEQUENCE public9.deliverypoints_point_id_seq OWNED BY public9.deliverypoints.point_id;


--
-- TOC entry 367 (class 1259 OID 39466)
-- Name: manufacturers; Type: TABLE; Schema: public9; Owner: postgres
--

CREATE TABLE public9.manufacturers (
    manufacturer_id integer NOT NULL,
    manufacturer_name text
);


ALTER TABLE public9.manufacturers OWNER TO postgres;

--
-- TOC entry 366 (class 1259 OID 39465)
-- Name: manufacturers_manufacturer_id_seq; Type: SEQUENCE; Schema: public9; Owner: postgres
--

CREATE SEQUENCE public9.manufacturers_manufacturer_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public9.manufacturers_manufacturer_id_seq OWNER TO postgres;

--
-- TOC entry 3627 (class 0 OID 0)
-- Dependencies: 366
-- Name: manufacturers_manufacturer_id_seq; Type: SEQUENCE OWNED BY; Schema: public9; Owner: postgres
--

ALTER SEQUENCE public9.manufacturers_manufacturer_id_seq OWNED BY public9.manufacturers.manufacturer_id;


--
-- TOC entry 377 (class 1259 OID 39526)
-- Name: orders; Type: TABLE; Schema: public9; Owner: postgres
--

CREATE TABLE public9.orders (
    order_id integer NOT NULL,
    article text,
    order_date date,
    delivery_date date,
    point_id integer,
    user_id integer,
    code text,
    status_id integer
);


ALTER TABLE public9.orders OWNER TO postgres;

--
-- TOC entry 376 (class 1259 OID 39525)
-- Name: orders_order_id_seq; Type: SEQUENCE; Schema: public9; Owner: postgres
--

CREATE SEQUENCE public9.orders_order_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public9.orders_order_id_seq OWNER TO postgres;

--
-- TOC entry 3628 (class 0 OID 0)
-- Dependencies: 376
-- Name: orders_order_id_seq; Type: SEQUENCE OWNED BY; Schema: public9; Owner: postgres
--

ALTER SEQUENCE public9.orders_order_id_seq OWNED BY public9.orders.order_id;


--
-- TOC entry 379 (class 1259 OID 39550)
-- Name: ordersproducts; Type: TABLE; Schema: public9; Owner: postgres
--

CREATE TABLE public9.ordersproducts (
    id integer NOT NULL,
    order_id integer,
    product_id integer
);


ALTER TABLE public9.ordersproducts OWNER TO postgres;

--
-- TOC entry 378 (class 1259 OID 39549)
-- Name: ordersproducts_id_seq; Type: SEQUENCE; Schema: public9; Owner: postgres
--

CREATE SEQUENCE public9.ordersproducts_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public9.ordersproducts_id_seq OWNER TO postgres;

--
-- TOC entry 3629 (class 0 OID 0)
-- Dependencies: 378
-- Name: ordersproducts_id_seq; Type: SEQUENCE OWNED BY; Schema: public9; Owner: postgres
--

ALTER SEQUENCE public9.ordersproducts_id_seq OWNED BY public9.ordersproducts.id;


--
-- TOC entry 375 (class 1259 OID 39502)
-- Name: products; Type: TABLE; Schema: public9; Owner: postgres
--

CREATE TABLE public9.products (
    product_id integer NOT NULL,
    article text,
    title text,
    unit text,
    cost numeric(10,2),
    supplier_id integer,
    manufacturer_id integer,
    category_id integer,
    discount integer,
    countinstock integer,
    description text,
    photo text
);


ALTER TABLE public9.products OWNER TO postgres;

--
-- TOC entry 374 (class 1259 OID 39501)
-- Name: products_product_id_seq; Type: SEQUENCE; Schema: public9; Owner: postgres
--

CREATE SEQUENCE public9.products_product_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public9.products_product_id_seq OWNER TO postgres;

--
-- TOC entry 3630 (class 0 OID 0)
-- Dependencies: 374
-- Name: products_product_id_seq; Type: SEQUENCE OWNED BY; Schema: public9; Owner: postgres
--

ALTER SEQUENCE public9.products_product_id_seq OWNED BY public9.products.product_id;


--
-- TOC entry 361 (class 1259 OID 39434)
-- Name: roles; Type: TABLE; Schema: public9; Owner: postgres
--

CREATE TABLE public9.roles (
    role_id integer NOT NULL,
    role_name text
);


ALTER TABLE public9.roles OWNER TO postgres;

--
-- TOC entry 360 (class 1259 OID 39433)
-- Name: roles_role_id_seq; Type: SEQUENCE; Schema: public9; Owner: postgres
--

CREATE SEQUENCE public9.roles_role_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public9.roles_role_id_seq OWNER TO postgres;

--
-- TOC entry 3631 (class 0 OID 0)
-- Dependencies: 360
-- Name: roles_role_id_seq; Type: SEQUENCE OWNED BY; Schema: public9; Owner: postgres
--

ALTER SEQUENCE public9.roles_role_id_seq OWNED BY public9.roles.role_id;


--
-- TOC entry 373 (class 1259 OID 39493)
-- Name: statuses; Type: TABLE; Schema: public9; Owner: postgres
--

CREATE TABLE public9.statuses (
    status_id integer NOT NULL,
    status_name text
);


ALTER TABLE public9.statuses OWNER TO postgres;

--
-- TOC entry 372 (class 1259 OID 39492)
-- Name: statuses_status_id_seq; Type: SEQUENCE; Schema: public9; Owner: postgres
--

CREATE SEQUENCE public9.statuses_status_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public9.statuses_status_id_seq OWNER TO postgres;

--
-- TOC entry 3632 (class 0 OID 0)
-- Dependencies: 372
-- Name: statuses_status_id_seq; Type: SEQUENCE OWNED BY; Schema: public9; Owner: postgres
--

ALTER SEQUENCE public9.statuses_status_id_seq OWNED BY public9.statuses.status_id;


--
-- TOC entry 365 (class 1259 OID 39457)
-- Name: suppliers; Type: TABLE; Schema: public9; Owner: postgres
--

CREATE TABLE public9.suppliers (
    supplier_id integer NOT NULL,
    supplier_name text
);


ALTER TABLE public9.suppliers OWNER TO postgres;

--
-- TOC entry 364 (class 1259 OID 39456)
-- Name: suppliers_supplier_id_seq; Type: SEQUENCE; Schema: public9; Owner: postgres
--

CREATE SEQUENCE public9.suppliers_supplier_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public9.suppliers_supplier_id_seq OWNER TO postgres;

--
-- TOC entry 3633 (class 0 OID 0)
-- Dependencies: 364
-- Name: suppliers_supplier_id_seq; Type: SEQUENCE OWNED BY; Schema: public9; Owner: postgres
--

ALTER SEQUENCE public9.suppliers_supplier_id_seq OWNED BY public9.suppliers.supplier_id;


--
-- TOC entry 363 (class 1259 OID 39443)
-- Name: users; Type: TABLE; Schema: public9; Owner: postgres
--

CREATE TABLE public9.users (
    user_id integer NOT NULL,
    role_id integer,
    fullname text,
    login text,
    password text
);


ALTER TABLE public9.users OWNER TO postgres;

--
-- TOC entry 362 (class 1259 OID 39442)
-- Name: users_user_id_seq; Type: SEQUENCE; Schema: public9; Owner: postgres
--

CREATE SEQUENCE public9.users_user_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public9.users_user_id_seq OWNER TO postgres;

--
-- TOC entry 3634 (class 0 OID 0)
-- Dependencies: 362
-- Name: users_user_id_seq; Type: SEQUENCE OWNED BY; Schema: public9; Owner: postgres
--

ALTER SEQUENCE public9.users_user_id_seq OWNED BY public9.users.user_id;


--
-- TOC entry 3423 (class 2604 OID 39478)
-- Name: categories category_id; Type: DEFAULT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.categories ALTER COLUMN category_id SET DEFAULT nextval('public9.categories_category_id_seq'::regclass);


--
-- TOC entry 3424 (class 2604 OID 39487)
-- Name: deliverypoints point_id; Type: DEFAULT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.deliverypoints ALTER COLUMN point_id SET DEFAULT nextval('public9.deliverypoints_point_id_seq'::regclass);


--
-- TOC entry 3422 (class 2604 OID 39469)
-- Name: manufacturers manufacturer_id; Type: DEFAULT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.manufacturers ALTER COLUMN manufacturer_id SET DEFAULT nextval('public9.manufacturers_manufacturer_id_seq'::regclass);


--
-- TOC entry 3427 (class 2604 OID 39529)
-- Name: orders order_id; Type: DEFAULT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.orders ALTER COLUMN order_id SET DEFAULT nextval('public9.orders_order_id_seq'::regclass);


--
-- TOC entry 3428 (class 2604 OID 39553)
-- Name: ordersproducts id; Type: DEFAULT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.ordersproducts ALTER COLUMN id SET DEFAULT nextval('public9.ordersproducts_id_seq'::regclass);


--
-- TOC entry 3426 (class 2604 OID 39505)
-- Name: products product_id; Type: DEFAULT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.products ALTER COLUMN product_id SET DEFAULT nextval('public9.products_product_id_seq'::regclass);


--
-- TOC entry 3419 (class 2604 OID 39437)
-- Name: roles role_id; Type: DEFAULT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.roles ALTER COLUMN role_id SET DEFAULT nextval('public9.roles_role_id_seq'::regclass);


--
-- TOC entry 3425 (class 2604 OID 39496)
-- Name: statuses status_id; Type: DEFAULT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.statuses ALTER COLUMN status_id SET DEFAULT nextval('public9.statuses_status_id_seq'::regclass);


--
-- TOC entry 3421 (class 2604 OID 39460)
-- Name: suppliers supplier_id; Type: DEFAULT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.suppliers ALTER COLUMN supplier_id SET DEFAULT nextval('public9.suppliers_supplier_id_seq'::regclass);


--
-- TOC entry 3420 (class 2604 OID 39446)
-- Name: users user_id; Type: DEFAULT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.users ALTER COLUMN user_id SET DEFAULT nextval('public9.users_user_id_seq'::regclass);


--
-- TOC entry 3609 (class 0 OID 39475)
-- Dependencies: 369
-- Data for Name: categories; Type: TABLE DATA; Schema: public9; Owner: postgres
--

INSERT INTO public9.categories VALUES (1, 'Велосипед взрослый горный');
INSERT INTO public9.categories VALUES (2, 'Велосипед городской подростковый');
INSERT INTO public9.categories VALUES (3, 'Велосипед детский горный');


--
-- TOC entry 3611 (class 0 OID 39484)
-- Dependencies: 371
-- Data for Name: deliverypoints; Type: TABLE DATA; Schema: public9; Owner: postgres
--

INSERT INTO public9.deliverypoints VALUES (1, '420151, г. Лесной, ул. Вишневая, 32');
INSERT INTO public9.deliverypoints VALUES (2, '125061, г. Лесной, ул. Подгорная, 8');
INSERT INTO public9.deliverypoints VALUES (3, '630370, г. Лесной, ул. Шоссейная, 24');
INSERT INTO public9.deliverypoints VALUES (4, '400562, г. Лесной, ул. Зеленая, 32');
INSERT INTO public9.deliverypoints VALUES (5, '614510, г. Лесной, ул. Маяковского, 47');
INSERT INTO public9.deliverypoints VALUES (6, '410542, г. Лесной, ул. Светлая, 46');
INSERT INTO public9.deliverypoints VALUES (7, '620839, г. Лесной, ул. Цветочная, 8');
INSERT INTO public9.deliverypoints VALUES (8, '443890, г. Лесной, ул. Коммунистическая, 1');
INSERT INTO public9.deliverypoints VALUES (9, '603379, г. Лесной, ул. Спортивная, 46');
INSERT INTO public9.deliverypoints VALUES (10, '603721, г. Лесной, ул. Гоголя, 41');
INSERT INTO public9.deliverypoints VALUES (11, '410172, г. Лесной, ул. Северная, 13');
INSERT INTO public9.deliverypoints VALUES (12, '614611, г. Лесной, ул. Молодежная, 50');
INSERT INTO public9.deliverypoints VALUES (13, '454311, г.Лесной, ул. Новая, 19');
INSERT INTO public9.deliverypoints VALUES (14, '660007, г.Лесной, ул. Октябрьская, 19');
INSERT INTO public9.deliverypoints VALUES (15, '603036, г. Лесной, ул. Садовая, 4');
INSERT INTO public9.deliverypoints VALUES (16, '394060, г.Лесной, ул. Фрунзе, 43');
INSERT INTO public9.deliverypoints VALUES (17, '410661, г. Лесной, ул. Школьная, 50');
INSERT INTO public9.deliverypoints VALUES (18, '625590, г. Лесной, ул. Коммунистическая, 20');
INSERT INTO public9.deliverypoints VALUES (19, '625683, г. Лесной, ул. 8 Марта');
INSERT INTO public9.deliverypoints VALUES (20, '450983, г.Лесной, ул. Комсомольская, 26');
INSERT INTO public9.deliverypoints VALUES (21, '394782, г. Лесной, ул. Чехова, 3');
INSERT INTO public9.deliverypoints VALUES (22, '603002, г. Лесной, ул. Дзержинского, 28');
INSERT INTO public9.deliverypoints VALUES (23, '450558, г. Лесной, ул. Набережная, 30');
INSERT INTO public9.deliverypoints VALUES (24, '344288, г. Лесной, ул. Чехова, 1');
INSERT INTO public9.deliverypoints VALUES (25, '614164, г.Лесной,  ул. Степная, 30');
INSERT INTO public9.deliverypoints VALUES (26, '394242, г. Лесной, ул. Коммунистическая, 43');
INSERT INTO public9.deliverypoints VALUES (27, '660540, г. Лесной, ул. Солнечная, 25');
INSERT INTO public9.deliverypoints VALUES (28, '125837, г. Лесной, ул. Шоссейная, 40');
INSERT INTO public9.deliverypoints VALUES (29, '125703, г. Лесной, ул. Партизанская, 49');
INSERT INTO public9.deliverypoints VALUES (30, '625283, г. Лесной, ул. Победы, 46');
INSERT INTO public9.deliverypoints VALUES (31, '614753, г. Лесной, ул. Полевая, 35');
INSERT INTO public9.deliverypoints VALUES (32, '426030, г. Лесной, ул. Маяковского, 44');
INSERT INTO public9.deliverypoints VALUES (33, '450375, г. Лесной ул. Клубная, 44');
INSERT INTO public9.deliverypoints VALUES (34, '625560, г. Лесной, ул. Некрасова, 12');
INSERT INTO public9.deliverypoints VALUES (35, '630201, г. Лесной, ул. Комсомольская, 17');
INSERT INTO public9.deliverypoints VALUES (36, '190949, г. Лесной, ул. Мичурина, 26');


--
-- TOC entry 3607 (class 0 OID 39466)
-- Dependencies: 367
-- Data for Name: manufacturers; Type: TABLE DATA; Schema: public9; Owner: postgres
--

INSERT INTO public9.manufacturers VALUES (1, 'Slash');
INSERT INTO public9.manufacturers VALUES (2, 'Shimano');
INSERT INTO public9.manufacturers VALUES (3, 'Skill bike');
INSERT INTO public9.manufacturers VALUES (4, 'NEXT');
INSERT INTO public9.manufacturers VALUES (5, 'Aero');
INSERT INTO public9.manufacturers VALUES (6, 'Fizard');
INSERT INTO public9.manufacturers VALUES (7, 'kari');


--
-- TOC entry 3617 (class 0 OID 39526)
-- Dependencies: 377
-- Data for Name: orders; Type: TABLE DATA; Schema: public9; Owner: postgres
--

INSERT INTO public9.orders VALUES (1, '1', '2023-02-27', '2023-04-20', 1, 10, '901', 1);
INSERT INTO public9.orders VALUES (2, '2', '2022-09-28', '2023-04-21', 11, 1, '902', 1);
INSERT INTO public9.orders VALUES (3, '3', '2023-03-21', '2023-04-22', 2, 2, '903', 1);
INSERT INTO public9.orders VALUES (4, '4', '2023-02-20', '2023-04-23', 11, 3, '904', 2);
INSERT INTO public9.orders VALUES (5, '5', '2023-03-17', '2023-04-24', 2, 10, '905', 2);
INSERT INTO public9.orders VALUES (6, '6', '2023-03-01', '2023-04-25', 15, 1, '906', 2);
INSERT INTO public9.orders VALUES (7, '7', '2023-02-28', '2023-04-26', 3, 2, '907', 2);
INSERT INTO public9.orders VALUES (8, '8', '2023-03-31', '2023-04-27', 19, 3, '908', 1);
INSERT INTO public9.orders VALUES (9, '9', '2023-04-02', '2023-04-28', 5, 10, '909', 1);
INSERT INTO public9.orders VALUES (10, '10', '2023-04-03', '2023-04-29', 19, 10, '910', 1);


--
-- TOC entry 3619 (class 0 OID 39550)
-- Dependencies: 379
-- Data for Name: ordersproducts; Type: TABLE DATA; Schema: public9; Owner: postgres
--



--
-- TOC entry 3615 (class 0 OID 39502)
-- Dependencies: 375
-- Data for Name: products; Type: TABLE DATA; Schema: public9; Owner: postgres
--

INSERT INTO public9.products VALUES (1, 'А112Т4', 'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 17" Черный (162-172 см)', 'шт.', 19775.00, 1, 1, 1, 30, 15, 'Горный велосипед Slash Stream 27.5 (2025) – легкий и надежный компаньон для поездок по пересеченной местности. Мощные шатуны интенсивно передают усилия мышц на вал каретки. ', '1.jpg');
INSERT INTO public9.products VALUES (2, 'G843H5', 'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 19" Синий (172-182 см)', 'шт.', 19791.00, 1, 1, 1, 30, 9, 'В комплектацию включены дисковые механические тормоза RPT DSC-310. Особый упор разработчики рамы данной модели сделали на увеличение прочности мест наибольшей нагрузки. ', '2.jpg');
INSERT INTO public9.products VALUES (3, 'D325D4', 'Велосипед городской подростковый серый', 'шт.', 9919.00, 2, 2, 2, 5, 12, 'Городской подростковый велосипед - идеальный выбор для активного образа жизни!
Откройте для себя комфорт и свободу передвижения с нашим стильным городским велосипедом. ', '3.jpg');
INSERT INTO public9.products VALUES (4, 'S432T5', 'Велосипед Skill Bike 3051, городской, 21 скорость, сталь, 29" колеса, черно-красный', 'шт.', 16442.00, 3, 3, 2, 15, 15, 'SKILL BIKE модель 3051 - горный велосипед на спицах, обеспечивающий уверенную и комфортную езду как по городским улицам, так и по горной местности.', '4.jpg');
INSERT INTO public9.products VALUES (5, 'F325D4', 'Велосипед Skillbike 3052, горный, складной, рама 17 дюймов, колеса 26 дюймов, 21 скорость', 'шт.', 17985.00, 3, 3, 1, 18, 50, 'SKILL BIKE модель 3052 - велосипед складной, предназначен для тех, кто ценит комфорт, стиль и максимальную мобильность. Горный велосипед легко помещается в багажник и идеально подходит для активных поездок в городской суете.', '5.jpg');
INSERT INTO public9.products VALUES (6, 'G432G6', 'Велосипед Skill Bike 3053, горный, двухподвесный, рама 17 дюймов, колеса 26 дюймов, 21 скорость', 'шт.', 17621.00, 3, 3, 1, 20, 0, 'SKILL BIKE модель 3053 - горный велосипед на литых дисках, имеет амортизаторы как на переднем, так и на заднем колесе.', '6.jpg');
INSERT INTO public9.products VALUES (7, 'H542F5', 'Велосипед MILANO M300, горный, для взрослых, 26", 7 скоростей', 'шт.', 13509.00, 4, 4, 1, 4, 5, 'Горный велосипед MILANO M300 с диаметром колес 26 дюйма подойдет для подростков и взрослых, без усилий позволит преодолевать любые непроходимые каменистые поверхности и зоны бездорожья.', '7.jpg');
INSERT INTO public9.products VALUES (8, 'C346F5', 'Горный велосипед скоростной, колёса 24", рама - 14", черно-красный', 'шт.', 15212.00, 4, 5, 3, 5, 4, 'Горный велосипед – это надежный и стильный выбор для любителей активного отдыха. Удобное седло из искусственной кожи и наличие подножки добавляют удобства во время поездок.', '8.jpg');
INSERT INTO public9.products VALUES (9, 'F256G6', '26" Велосипед Fizard, 15" алюминий, дисковые тормоза, 21 скорость, серый', 'шт.', 15126.00, 4, 6, 3, 25, 3, 'Горный велосипед Fizard — надёжный универсальный маунтинбайк для города и бездорожья.', '9.jpg');
INSERT INTO public9.products VALUES (10, 'J532V5', 'Велосипед двухколесный детский 14 дюймов, со светящимися колесами, черный', 'шт.', 6417.00, 5, 7, 3, 8, 6, '
Велосипед двухколесный детский 14 дюймов от Kari - это надежный и безопасный транспорт для вашего ребенка.', '');


--
-- TOC entry 3601 (class 0 OID 39434)
-- Dependencies: 361
-- Data for Name: roles; Type: TABLE DATA; Schema: public9; Owner: postgres
--

INSERT INTO public9.roles VALUES (1, 'Администратор');
INSERT INTO public9.roles VALUES (2, 'Менеджер');
INSERT INTO public9.roles VALUES (3, 'Авторизированный клиент');


--
-- TOC entry 3613 (class 0 OID 39493)
-- Dependencies: 373
-- Data for Name: statuses; Type: TABLE DATA; Schema: public9; Owner: postgres
--

INSERT INTO public9.statuses VALUES (1, 'Новый');
INSERT INTO public9.statuses VALUES (2, 'Завершен');


--
-- TOC entry 3605 (class 0 OID 39457)
-- Dependencies: 365
-- Data for Name: suppliers; Type: TABLE DATA; Schema: public9; Owner: postgres
--

INSERT INTO public9.suppliers VALUES (1, 'ВелоСтрана');
INSERT INTO public9.suppliers VALUES (2, 'ЯндексМаркет');
INSERT INTO public9.suppliers VALUES (3, 'Скилс');
INSERT INTO public9.suppliers VALUES (4, 'ПерспективаГрупп');
INSERT INTO public9.suppliers VALUES (5, 'kari');


--
-- TOC entry 3603 (class 0 OID 39443)
-- Dependencies: 363
-- Data for Name: users; Type: TABLE DATA; Schema: public9; Owner: postgres
--

INSERT INTO public9.users VALUES (1, 1, 'Никифорова Весения Николаевна', '94d5ous@gmail.com', 'uzWC67');
INSERT INTO public9.users VALUES (2, 1, 'Сазонов Руслан Германович', 'uth4iz@mail.com', '2L6KZG');
INSERT INTO public9.users VALUES (3, 1, 'Одинцов Серафим Артёмович', '5d4zbu@tutanota.com', 'rwVDh9');
INSERT INTO public9.users VALUES (4, 1, 'Ситдикова Елена Анатольевна', 'ptec8ym@yahoo.com', 'LdNyos');
INSERT INTO public9.users VALUES (5, 2, 'Ворсин Петр Евгеньевич', '1qz4kw@mail.com', 'gynQMT');
INSERT INTO public9.users VALUES (6, 2, 'Старикова Елена Павловна', '4np6se@mail.com', 'AtnDjr');
INSERT INTO public9.users VALUES (7, 3, 'Никифорова Анна Семеновна', 'yzls62@outlook.com', 'JlFRCZ');
INSERT INTO public9.users VALUES (8, 3, 'Стелина Евгения Петровна', '1diph5e@tutanota.com', '8ntwUp');
INSERT INTO public9.users VALUES (9, 3, 'Михайлюк Анна Вячеславовна', 'tjde7c@yahoo.com', 'YOyhfR');
INSERT INTO public9.users VALUES (10, 3, 'Степанов Михаил Артёмович', 'wpmrc3do@tutanota.com', 'RSbvHv');


--
-- TOC entry 3635 (class 0 OID 0)
-- Dependencies: 368
-- Name: categories_category_id_seq; Type: SEQUENCE SET; Schema: public9; Owner: postgres
--

SELECT pg_catalog.setval('public9.categories_category_id_seq', 3, true);


--
-- TOC entry 3636 (class 0 OID 0)
-- Dependencies: 370
-- Name: deliverypoints_point_id_seq; Type: SEQUENCE SET; Schema: public9; Owner: postgres
--

SELECT pg_catalog.setval('public9.deliverypoints_point_id_seq', 36, true);


--
-- TOC entry 3637 (class 0 OID 0)
-- Dependencies: 366
-- Name: manufacturers_manufacturer_id_seq; Type: SEQUENCE SET; Schema: public9; Owner: postgres
--

SELECT pg_catalog.setval('public9.manufacturers_manufacturer_id_seq', 10, true);


--
-- TOC entry 3638 (class 0 OID 0)
-- Dependencies: 376
-- Name: orders_order_id_seq; Type: SEQUENCE SET; Schema: public9; Owner: postgres
--

SELECT pg_catalog.setval('public9.orders_order_id_seq', 10, true);


--
-- TOC entry 3639 (class 0 OID 0)
-- Dependencies: 378
-- Name: ordersproducts_id_seq; Type: SEQUENCE SET; Schema: public9; Owner: postgres
--

SELECT pg_catalog.setval('public9.ordersproducts_id_seq', 1, false);


--
-- TOC entry 3640 (class 0 OID 0)
-- Dependencies: 374
-- Name: products_product_id_seq; Type: SEQUENCE SET; Schema: public9; Owner: postgres
--

SELECT pg_catalog.setval('public9.products_product_id_seq', 10, true);


--
-- TOC entry 3641 (class 0 OID 0)
-- Dependencies: 360
-- Name: roles_role_id_seq; Type: SEQUENCE SET; Schema: public9; Owner: postgres
--

SELECT pg_catalog.setval('public9.roles_role_id_seq', 3, true);


--
-- TOC entry 3642 (class 0 OID 0)
-- Dependencies: 372
-- Name: statuses_status_id_seq; Type: SEQUENCE SET; Schema: public9; Owner: postgres
--

SELECT pg_catalog.setval('public9.statuses_status_id_seq', 2, true);


--
-- TOC entry 3643 (class 0 OID 0)
-- Dependencies: 364
-- Name: suppliers_supplier_id_seq; Type: SEQUENCE SET; Schema: public9; Owner: postgres
--

SELECT pg_catalog.setval('public9.suppliers_supplier_id_seq', 5, true);


--
-- TOC entry 3644 (class 0 OID 0)
-- Dependencies: 362
-- Name: users_user_id_seq; Type: SEQUENCE SET; Schema: public9; Owner: postgres
--

SELECT pg_catalog.setval('public9.users_user_id_seq', 10, true);


--
-- TOC entry 3438 (class 2606 OID 39482)
-- Name: categories categories_pkey; Type: CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.categories
    ADD CONSTRAINT categories_pkey PRIMARY KEY (category_id);


--
-- TOC entry 3440 (class 2606 OID 39491)
-- Name: deliverypoints deliverypoints_pkey; Type: CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.deliverypoints
    ADD CONSTRAINT deliverypoints_pkey PRIMARY KEY (point_id);


--
-- TOC entry 3436 (class 2606 OID 39473)
-- Name: manufacturers manufacturers_pkey; Type: CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.manufacturers
    ADD CONSTRAINT manufacturers_pkey PRIMARY KEY (manufacturer_id);


--
-- TOC entry 3446 (class 2606 OID 39533)
-- Name: orders orders_pkey; Type: CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.orders
    ADD CONSTRAINT orders_pkey PRIMARY KEY (order_id);


--
-- TOC entry 3448 (class 2606 OID 39555)
-- Name: ordersproducts ordersproducts_pkey; Type: CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.ordersproducts
    ADD CONSTRAINT ordersproducts_pkey PRIMARY KEY (id);


--
-- TOC entry 3444 (class 2606 OID 39509)
-- Name: products products_pkey; Type: CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.products
    ADD CONSTRAINT products_pkey PRIMARY KEY (product_id);


--
-- TOC entry 3430 (class 2606 OID 39441)
-- Name: roles roles_pkey; Type: CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.roles
    ADD CONSTRAINT roles_pkey PRIMARY KEY (role_id);


--
-- TOC entry 3442 (class 2606 OID 39500)
-- Name: statuses statuses_pkey; Type: CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.statuses
    ADD CONSTRAINT statuses_pkey PRIMARY KEY (status_id);


--
-- TOC entry 3434 (class 2606 OID 39464)
-- Name: suppliers suppliers_pkey; Type: CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.suppliers
    ADD CONSTRAINT suppliers_pkey PRIMARY KEY (supplier_id);


--
-- TOC entry 3432 (class 2606 OID 39450)
-- Name: users users_pkey; Type: CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.users
    ADD CONSTRAINT users_pkey PRIMARY KEY (user_id);


--
-- TOC entry 3453 (class 2606 OID 39534)
-- Name: orders orders_point_id_fkey; Type: FK CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.orders
    ADD CONSTRAINT orders_point_id_fkey FOREIGN KEY (point_id) REFERENCES public9.deliverypoints(point_id) ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 3454 (class 2606 OID 39544)
-- Name: orders orders_status_id_fkey; Type: FK CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.orders
    ADD CONSTRAINT orders_status_id_fkey FOREIGN KEY (status_id) REFERENCES public9.statuses(status_id) ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 3455 (class 2606 OID 39539)
-- Name: orders orders_user_id_fkey; Type: FK CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.orders
    ADD CONSTRAINT orders_user_id_fkey FOREIGN KEY (user_id) REFERENCES public9.users(user_id) ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 3456 (class 2606 OID 39556)
-- Name: ordersproducts ordersproducts_order_id_fkey; Type: FK CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.ordersproducts
    ADD CONSTRAINT ordersproducts_order_id_fkey FOREIGN KEY (order_id) REFERENCES public9.orders(order_id) ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 3457 (class 2606 OID 39561)
-- Name: ordersproducts ordersproducts_product_id_fkey; Type: FK CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.ordersproducts
    ADD CONSTRAINT ordersproducts_product_id_fkey FOREIGN KEY (product_id) REFERENCES public9.products(product_id) ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 3450 (class 2606 OID 39520)
-- Name: products products_category_id_fkey; Type: FK CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.products
    ADD CONSTRAINT products_category_id_fkey FOREIGN KEY (category_id) REFERENCES public9.categories(category_id) ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 3451 (class 2606 OID 39515)
-- Name: products products_manufacturer_id_fkey; Type: FK CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.products
    ADD CONSTRAINT products_manufacturer_id_fkey FOREIGN KEY (manufacturer_id) REFERENCES public9.manufacturers(manufacturer_id) ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 3452 (class 2606 OID 39510)
-- Name: products products_supplier_id_fkey; Type: FK CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.products
    ADD CONSTRAINT products_supplier_id_fkey FOREIGN KEY (supplier_id) REFERENCES public9.suppliers(supplier_id) ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 3449 (class 2606 OID 39451)
-- Name: users users_role_id_fkey; Type: FK CONSTRAINT; Schema: public9; Owner: postgres
--

ALTER TABLE ONLY public9.users
    ADD CONSTRAINT users_role_id_fkey FOREIGN KEY (role_id) REFERENCES public9.roles(role_id) ON UPDATE CASCADE ON DELETE CASCADE;


-- Completed on 2026-06-03 17:40:43

--
-- PostgreSQL database dump complete
--

