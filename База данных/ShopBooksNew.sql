--
-- PostgreSQL database dump
--

\restrict qswf71ITzvbFCUbiZfbtD5n7IBhIiWhmvPADRGHlnqXAbEWr9zzkcHby7Noky2Y

-- Dumped from database version 18.1
-- Dumped by pg_dump version 18.1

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
-- Name: Books; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Books" (
    "BookId" integer NOT NULL,
    "Author" character varying(200) NOT NULL,
    "Genre" character varying(200) NOT NULL,
    "Publisher" text NOT NULL,
    "Title" character varying(200) NOT NULL,
    "PublicationYear" integer,
    "SellingPrice" numeric(10,2) NOT NULL,
    "PurchasePrice" numeric(10,2) NOT NULL,
    "StockQuantity" integer DEFAULT 0 NOT NULL,
    "Description" text,
    CONSTRAINT "Books_PurchasePrice_check" CHECK (("PurchasePrice" > (0)::numeric)),
    CONSTRAINT "Books_SellingPrice_check" CHECK (("SellingPrice" > (0)::numeric)),
    CONSTRAINT "Books_StockQuantity_check" CHECK (("StockQuantity" >= 0))
);


--
-- Name: Books_BookId_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Books_BookId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Books_BookId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Books_BookId_seq" OWNED BY public."Books"."BookId";


--
-- Name: Clients; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Clients" (
    "ClientId" integer NOT NULL,
    "FullName" character varying(150) NOT NULL,
    "Phone" character varying(20),
    "Email" character varying(100),
    "Password" character varying(255) DEFAULT '$2a$11$default'::character varying NOT NULL,
    "DeliveryAddress" text
);


--
-- Name: Clients_ClientId_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Clients_ClientId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Clients_ClientId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Clients_ClientId_seq" OWNED BY public."Clients"."ClientId";


--
-- Name: CustomerOrders; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."CustomerOrders" (
    "OrderId" integer NOT NULL,
    "ClientId" integer NOT NULL,
    "EmployeeId" integer NOT NULL,
    "OrderDate" date DEFAULT CURRENT_DATE NOT NULL,
    "TotalAmount" numeric(10,2) DEFAULT 0,
    "Status" character varying(50) DEFAULT 'новый'::character varying NOT NULL,
    CONSTRAINT "CustomerOrders_Status_check" CHECK ((("Status")::text = ANY ((ARRAY['новый'::character varying, 'подтверждён'::character varying, 'отгружен'::character varying, 'завершён'::character varying, 'отменён'::character varying])::text[])))
);


--
-- Name: CustomerOrders_OrderId_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."CustomerOrders_OrderId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: CustomerOrders_OrderId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."CustomerOrders_OrderId_seq" OWNED BY public."CustomerOrders"."OrderId";


--
-- Name: Employees; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Employees" (
    "EmployeeId" integer NOT NULL,
    "PositionId" integer NOT NULL,
    "FullName" character varying(150) NOT NULL,
    "Phone" character varying(20),
    "Email" character varying(100),
    "Login" character varying(50) NOT NULL,
    "Password" character varying(255) NOT NULL
);


--
-- Name: Employees_EmployeeId_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Employees_EmployeeId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Employees_EmployeeId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Employees_EmployeeId_seq" OWNED BY public."Employees"."EmployeeId";


--
-- Name: OperationTypes; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."OperationTypes" (
    "OperationTypeId" integer NOT NULL,
    "Name" character varying(200) NOT NULL
);


--
-- Name: OperationTypes_OperationTypeId_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."OperationTypes_OperationTypeId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: OperationTypes_OperationTypeId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."OperationTypes_OperationTypeId_seq" OWNED BY public."OperationTypes"."OperationTypeId";


--
-- Name: OrderItems; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."OrderItems" (
    "OrderItemId" integer NOT NULL,
    "OrderId" integer NOT NULL,
    "BookId" integer NOT NULL,
    "Quantity" integer NOT NULL,
    "Price" numeric(10,2) NOT NULL,
    "Amount" numeric(10,2) NOT NULL,
    CONSTRAINT "OrderItems_Amount_check" CHECK (("Amount" > (0)::numeric)),
    CONSTRAINT "OrderItems_Price_check" CHECK (("Price" > (0)::numeric)),
    CONSTRAINT "OrderItems_Quantity_check" CHECK (("Quantity" > 0))
);


--
-- Name: OrderItems_OrderItemId_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."OrderItems_OrderItemId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: OrderItems_OrderItemId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."OrderItems_OrderItemId_seq" OWNED BY public."OrderItems"."OrderItemId";


--
-- Name: Positions; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Positions" (
    "PositionId" integer NOT NULL,
    "Name" character varying(100) NOT NULL
);


--
-- Name: Positions_PositionId_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Positions_PositionId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Positions_PositionId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Positions_PositionId_seq" OWNED BY public."Positions"."PositionId";


--
-- Name: Suppliers; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Suppliers" (
    "SupplierId" integer NOT NULL,
    "Name" character varying(150) NOT NULL,
    "Phone" character varying(20),
    "Email" character varying(100),
    "Address" text
);


--
-- Name: Suppliers_SupplierId_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Suppliers_SupplierId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Suppliers_SupplierId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Suppliers_SupplierId_seq" OWNED BY public."Suppliers"."SupplierId";


--
-- Name: Supplies; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Supplies" (
    "SupplyId" integer NOT NULL,
    "SupplierId" integer NOT NULL,
    "EmployeeId" integer NOT NULL,
    "SupplyDate" date DEFAULT CURRENT_DATE NOT NULL,
    "TotalAmount" numeric(10,2) DEFAULT 0,
    "Status" character varying(50) DEFAULT 'заказан'::character varying NOT NULL,
    CONSTRAINT "Supplies_Status_check" CHECK ((("Status")::text = ANY ((ARRAY['заказан'::character varying, 'в пути'::character varying, 'получен'::character varying, 'отменён'::character varying])::text[])))
);


--
-- Name: Supplies_SupplyId_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Supplies_SupplyId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Supplies_SupplyId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Supplies_SupplyId_seq" OWNED BY public."Supplies"."SupplyId";


--
-- Name: SupplyItems; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."SupplyItems" (
    "SupplyItemId" integer NOT NULL,
    "SupplyId" integer NOT NULL,
    "BookId" integer NOT NULL,
    "Quantity" integer NOT NULL,
    "PurchasePrice" numeric(10,2) NOT NULL,
    "Amount" numeric(10,2) NOT NULL,
    CONSTRAINT "SupplyItems_Amount_check" CHECK (("Amount" > (0)::numeric)),
    CONSTRAINT "SupplyItems_PurchasePrice_check" CHECK (("PurchasePrice" > (0)::numeric)),
    CONSTRAINT "SupplyItems_Quantity_check" CHECK (("Quantity" > 0))
);


--
-- Name: SupplyItems_SupplyItemId_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."SupplyItems_SupplyItemId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: SupplyItems_SupplyItemId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."SupplyItems_SupplyItemId_seq" OWNED BY public."SupplyItems"."SupplyItemId";


--
-- Name: WarehouseOperations; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."WarehouseOperations" (
    "OperationId" integer NOT NULL,
    "BookId" integer NOT NULL,
    "EmployeeId" integer NOT NULL,
    "OperationTypeId" integer NOT NULL,
    "Quantity" integer NOT NULL,
    "OperationDate" date DEFAULT CURRENT_DATE NOT NULL,
    "Comment" text
);


--
-- Name: WarehouseOperations_OperationId_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."WarehouseOperations_OperationId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: WarehouseOperations_OperationId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."WarehouseOperations_OperationId_seq" OWNED BY public."WarehouseOperations"."OperationId";


--
-- Name: Books BookId; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Books" ALTER COLUMN "BookId" SET DEFAULT nextval('public."Books_BookId_seq"'::regclass);


--
-- Name: Clients ClientId; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Clients" ALTER COLUMN "ClientId" SET DEFAULT nextval('public."Clients_ClientId_seq"'::regclass);


--
-- Name: CustomerOrders OrderId; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."CustomerOrders" ALTER COLUMN "OrderId" SET DEFAULT nextval('public."CustomerOrders_OrderId_seq"'::regclass);


--
-- Name: Employees EmployeeId; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Employees" ALTER COLUMN "EmployeeId" SET DEFAULT nextval('public."Employees_EmployeeId_seq"'::regclass);


--
-- Name: OperationTypes OperationTypeId; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."OperationTypes" ALTER COLUMN "OperationTypeId" SET DEFAULT nextval('public."OperationTypes_OperationTypeId_seq"'::regclass);


--
-- Name: OrderItems OrderItemId; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."OrderItems" ALTER COLUMN "OrderItemId" SET DEFAULT nextval('public."OrderItems_OrderItemId_seq"'::regclass);


--
-- Name: Positions PositionId; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Positions" ALTER COLUMN "PositionId" SET DEFAULT nextval('public."Positions_PositionId_seq"'::regclass);


--
-- Name: Suppliers SupplierId; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Suppliers" ALTER COLUMN "SupplierId" SET DEFAULT nextval('public."Suppliers_SupplierId_seq"'::regclass);


--
-- Name: Supplies SupplyId; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Supplies" ALTER COLUMN "SupplyId" SET DEFAULT nextval('public."Supplies_SupplyId_seq"'::regclass);


--
-- Name: SupplyItems SupplyItemId; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SupplyItems" ALTER COLUMN "SupplyItemId" SET DEFAULT nextval('public."SupplyItems_SupplyItemId_seq"'::regclass);


--
-- Name: WarehouseOperations OperationId; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."WarehouseOperations" ALTER COLUMN "OperationId" SET DEFAULT nextval('public."WarehouseOperations_OperationId_seq"'::regclass);


--
-- Name: Books Books_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Books"
    ADD CONSTRAINT "Books_pkey" PRIMARY KEY ("BookId");


--
-- Name: Clients Clients_Email_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Clients"
    ADD CONSTRAINT "Clients_Email_key" UNIQUE ("Email");


--
-- Name: Clients Clients_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Clients"
    ADD CONSTRAINT "Clients_pkey" PRIMARY KEY ("ClientId");


--
-- Name: CustomerOrders CustomerOrders_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."CustomerOrders"
    ADD CONSTRAINT "CustomerOrders_pkey" PRIMARY KEY ("OrderId");


--
-- Name: Employees Employees_Email_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Employees"
    ADD CONSTRAINT "Employees_Email_key" UNIQUE ("Email");


--
-- Name: Employees Employees_Login_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Employees"
    ADD CONSTRAINT "Employees_Login_key" UNIQUE ("Login");


--
-- Name: Employees Employees_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Employees"
    ADD CONSTRAINT "Employees_pkey" PRIMARY KEY ("EmployeeId");


--
-- Name: OperationTypes OperationTypes_Name_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."OperationTypes"
    ADD CONSTRAINT "OperationTypes_Name_key" UNIQUE ("Name");


--
-- Name: OperationTypes OperationTypes_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."OperationTypes"
    ADD CONSTRAINT "OperationTypes_pkey" PRIMARY KEY ("OperationTypeId");


--
-- Name: OrderItems OrderItems_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."OrderItems"
    ADD CONSTRAINT "OrderItems_pkey" PRIMARY KEY ("OrderItemId");


--
-- Name: Positions Positions_Name_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Positions"
    ADD CONSTRAINT "Positions_Name_key" UNIQUE ("Name");


--
-- Name: Positions Positions_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Positions"
    ADD CONSTRAINT "Positions_pkey" PRIMARY KEY ("PositionId");


--
-- Name: Suppliers Suppliers_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Suppliers"
    ADD CONSTRAINT "Suppliers_pkey" PRIMARY KEY ("SupplierId");


--
-- Name: Supplies Supplies_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Supplies"
    ADD CONSTRAINT "Supplies_pkey" PRIMARY KEY ("SupplyId");


--
-- Name: SupplyItems SupplyItems_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SupplyItems"
    ADD CONSTRAINT "SupplyItems_pkey" PRIMARY KEY ("SupplyItemId");


--
-- Name: WarehouseOperations WarehouseOperations_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."WarehouseOperations"
    ADD CONSTRAINT "WarehouseOperations_pkey" PRIMARY KEY ("OperationId");


--
-- Name: idx_book_title; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_book_title ON public."Books" USING btree ("Title");


--
-- Name: idx_order_client; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_order_client ON public."CustomerOrders" USING btree ("ClientId");


--
-- Name: idx_order_date; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_order_date ON public."CustomerOrders" USING btree ("OrderDate");


--
-- Name: idx_order_status; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_order_status ON public."CustomerOrders" USING btree ("Status");


--
-- Name: idx_supply_date; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_supply_date ON public."Supplies" USING btree ("SupplyDate");


--
-- Name: idx_warehouse_op_date; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_warehouse_op_date ON public."WarehouseOperations" USING btree ("OperationDate");


--
-- Name: idx_warehouse_op_type; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_warehouse_op_type ON public."WarehouseOperations" USING btree ("OperationTypeId");


--
-- Name: CustomerOrders CustomerOrders_ClientId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."CustomerOrders"
    ADD CONSTRAINT "CustomerOrders_ClientId_fkey" FOREIGN KEY ("ClientId") REFERENCES public."Clients"("ClientId");


--
-- Name: CustomerOrders CustomerOrders_EmployeeId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."CustomerOrders"
    ADD CONSTRAINT "CustomerOrders_EmployeeId_fkey" FOREIGN KEY ("EmployeeId") REFERENCES public."Employees"("EmployeeId");


--
-- Name: Employees Employees_PositionId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Employees"
    ADD CONSTRAINT "Employees_PositionId_fkey" FOREIGN KEY ("PositionId") REFERENCES public."Positions"("PositionId");


--
-- Name: OrderItems OrderItems_BookId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."OrderItems"
    ADD CONSTRAINT "OrderItems_BookId_fkey" FOREIGN KEY ("BookId") REFERENCES public."Books"("BookId");


--
-- Name: OrderItems OrderItems_OrderId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."OrderItems"
    ADD CONSTRAINT "OrderItems_OrderId_fkey" FOREIGN KEY ("OrderId") REFERENCES public."CustomerOrders"("OrderId") ON DELETE CASCADE;


--
-- Name: Supplies Supplies_EmployeeId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Supplies"
    ADD CONSTRAINT "Supplies_EmployeeId_fkey" FOREIGN KEY ("EmployeeId") REFERENCES public."Employees"("EmployeeId");


--
-- Name: Supplies Supplies_SupplierId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Supplies"
    ADD CONSTRAINT "Supplies_SupplierId_fkey" FOREIGN KEY ("SupplierId") REFERENCES public."Suppliers"("SupplierId");


--
-- Name: SupplyItems SupplyItems_BookId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SupplyItems"
    ADD CONSTRAINT "SupplyItems_BookId_fkey" FOREIGN KEY ("BookId") REFERENCES public."Books"("BookId");


--
-- Name: SupplyItems SupplyItems_SupplyId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SupplyItems"
    ADD CONSTRAINT "SupplyItems_SupplyId_fkey" FOREIGN KEY ("SupplyId") REFERENCES public."Supplies"("SupplyId") ON DELETE CASCADE;


--
-- Name: WarehouseOperations WarehouseOperations_BookId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."WarehouseOperations"
    ADD CONSTRAINT "WarehouseOperations_BookId_fkey" FOREIGN KEY ("BookId") REFERENCES public."Books"("BookId");


--
-- Name: WarehouseOperations WarehouseOperations_EmployeeId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."WarehouseOperations"
    ADD CONSTRAINT "WarehouseOperations_EmployeeId_fkey" FOREIGN KEY ("EmployeeId") REFERENCES public."Employees"("EmployeeId");


--
-- Name: WarehouseOperations WarehouseOperations_OperationTypeId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."WarehouseOperations"
    ADD CONSTRAINT "WarehouseOperations_OperationTypeId_fkey" FOREIGN KEY ("OperationTypeId") REFERENCES public."OperationTypes"("OperationTypeId");


--
-- PostgreSQL database dump complete
--

\unrestrict qswf71ITzvbFCUbiZfbtD5n7IBhIiWhmvPADRGHlnqXAbEWr9zzkcHby7Noky2Y


--
-- PostgreSQL database dump
--

\restrict rCnSbrWltenCaVlzvYc5C4K58hwmI5WNQpprmKRkGJ8GOTU3VKy9t5gKbhDeK79

-- Dumped from database version 18.1
-- Dumped by pg_dump version 18.1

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

--
-- Data for Name: Books; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."Books" VALUES (1, 'Михаил Булгаков', 'Классическая литература', 'Эксмо', 'Мастер и Маргарита', 2020, 650.00, 400.00, 25, 'Роман, сочетающий реальность и фантастику в Москве сталинской эпохи');
INSERT INTO public."Books" VALUES (2, 'Фёдор Достоевский', 'Классическая литература', 'АСТ', 'Преступление и наказание', 2019, 450.00, 280.00, 30, 'Моральные дилеммы молодого человека после совершения убийства');
INSERT INTO public."Books" VALUES (3, 'Лев Толстой', 'Классическая литература', 'Эксмо', 'Война и мир', 2021, 950.00, 600.00, 10, 'Эпическое повествование о русском обществе в эпоху Наполеоновских войн');
INSERT INTO public."Books" VALUES (4, 'Джоан Роулинг', 'Фэнтези', 'Азбука', 'Гарри Поттер и философский камень', 2022, 750.00, 480.00, 40, 'Мальчик узнаёт, что он волшебник');
INSERT INTO public."Books" VALUES (6, 'Михаил Булгаков', 'Роман', 'Эксмо', 'Собачье сердце', 2021, 350.00, 200.00, 20, 'Сатирическая история о превращении собаки в человека');
INSERT INTO public."Books" VALUES (7, 'Эрнест Хемингуэй', 'Классическая литература', 'АСТ', 'Старик и море', 2018, 400.00, 250.00, 18, 'Борьба рыбака с гигантским марлином');
INSERT INTO public."Books" VALUES (8, 'Габриэль Маркес', 'Роман', 'Азбука', 'Сто лет одиночества', 2019, 600.00, 380.00, 12, 'Многопоколенная сага о семье Буэндиа');
INSERT INTO public."Books" VALUES (10, 'Джейн Остин', 'Классическая литература', 'АСТ', 'Гордость и предубеждение', 2018, 380.00, 220.00, 28, 'История любви и социального положения в Англии эпохи Георга');
INSERT INTO public."Books" VALUES (11, 'Дж.Р.Р. Толкин', 'Фэнтези', 'Азбука', 'Хоббит', 2021, 520.00, 320.00, 35, 'Бильбо Бэггинс отправляется в неожиданное путешествие');
INSERT INTO public."Books" VALUES (13, 'Антуан Экзюпери', 'Роман', 'Эксмо', 'Маленький принц', 2019, 300.00, 180.00, 45, 'Поэтическая сказка о маленьком принце с астероида B-612');
INSERT INTO public."Books" VALUES (14, 'Харпер Ли', 'Классическая литература', 'АСТ', 'Убить пересмешника', 2017, 440.00, 270.00, 20, 'Расовая несправедливость на юге США');
INSERT INTO public."Books" VALUES (15, 'Фрэнсис Фицджеральд', 'Классическая литература', 'Азбука', 'Великий Гэтсби', 2020, 410.00, 250.00, 16, 'Американская мечта в эпоху джаза');
INSERT INTO public."Books" VALUES (16, 'Артур Конан Дойл', 'Детектив', 'Эксмо', 'Приключения Шерлока Холмса', 2021, 480.00, 300.00, 30, 'Сборник детективных рассказов о Шерлоке Холмсе');
INSERT INTO public."Books" VALUES (17, 'Герберт Уэллс', 'Научная фантастика', 'АСТ', 'Война миров', 2019, 370.00, 220.00, 25, 'Марсианское вторжение на Землю');
INSERT INTO public."Books" VALUES (18, 'Владимир Набоков', 'Роман', 'Эксмо', 'Лолита', 2018, 500.00, 310.00, 8, 'Противоречивый роман об одержимости');
INSERT INTO public."Books" VALUES (19, 'Агата Кристи', 'Детектив', 'Азбука', 'Убийство в «Восточном экспрессе»', 2022, 430.00, 260.00, 33, 'Эркюль Пуаро расследует убийство в поезде');
INSERT INTO public."Books" VALUES (20, 'Джек Лондон', 'Приключения', 'АСТ', 'Зов предков', 2020, 340.00, 200.00, 27, 'Путешествие собаки по дикой Аляске');
INSERT INTO public."Books" VALUES (12, 'Стивен Кинг', 'Ужасы', 'АСТ', 'Сияние', 2020, 580.00, 360.00, 13, 'Семья, запертая в проклятом отеле');
INSERT INTO public."Books" VALUES (9, 'Рэй Брэдбери', 'Научная фантастика', 'Эксмо', '451 градус по Фаренгейту', 2020, 420.00, 260.00, 21, 'Будущее, где книги запрещены и сжигаются');
INSERT INTO public."Books" VALUES (5, 'Джордж Оруэлл', 'Научная фантастика', 'АСТ', '1984', 2020, 550.00, 350.00, 13, 'Антиутопия о тоталитарном контроле');
INSERT INTO public."Books" VALUES (21, 'Александр Пушкин', 'Классическая литература', 'АСТ', 'Сказка о рыбаке и рыбке', 2020, 750.00, 350.00, 20, 'Классика российской поэзии');


--
-- Data for Name: Clients; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."Clients" VALUES (1, 'Смирнов Андрей Петрович', '+7-956-789-01-23', 'smirnov@mail.ru', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Москва, ул. Ленина, 10-5');
INSERT INTO public."Clients" VALUES (2, 'Кузнецова Ольга Игоревна', '+7-967-890-12-34', 'kuznetsova@yandex.ru', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Москва, пр. Мира, 25-12');
INSERT INTO public."Clients" VALUES (3, 'Новиков Павел Дмитриевич', '+7-978-901-23-45', 'novikov@gmail.com', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Москва, ул. Садовая, 5-8');
INSERT INTO public."Clients" VALUES (4, 'Попова Елена Владимировна', '+7-921-234-56-78', 'popova@mail.ru', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Санкт-Петербург, ул. Гагарина, 15-3');
INSERT INTO public."Clients" VALUES (5, 'Семёнов Игорь Петрович', '+7-922-345-67-89', 'semenov@yandex.ru', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Санкт-Петербург, пр. Победы, 8-14');
INSERT INTO public."Clients" VALUES (6, 'Васильева Анна Михайловна', '+7-923-456-78-90', 'vasilyeva@mail.ru', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Москва, ул. Кирова, 22-7');
INSERT INTO public."Clients" VALUES (7, 'Козлов Денис Андреевич', '+7-924-567-89-01', 'kozlov@gmail.com', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Москва, ул. Лесная, 3-11');
INSERT INTO public."Clients" VALUES (8, 'Морозова Татьяна Викторовна', '+7-925-678-90-12', 'morozova@yandex.ru', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Новосибирск, ул. Советская, 45-6');
INSERT INTO public."Clients" VALUES (9, 'Волков Александр Сергеевич', '+7-926-789-01-23', 'volkov@mail.ru', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Москва, ул. Парковая, 12-9');
INSERT INTO public."Clients" VALUES (10, 'Зайцева Надежда Ивановна', '+7-927-890-12-34', 'zaitseva@gmail.com', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Москва, ул. Школьная, 7-4');
INSERT INTO public."Clients" VALUES (11, 'Лебедев Максим Олегович', '+7-928-901-23-45', 'lebedev@yandex.ru', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Казань, ул. Речная, 18-2');
INSERT INTO public."Clients" VALUES (12, 'Козлова Вера Павловна', '+7-929-012-34-56', 'kozlova@mail.ru', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Москва, ул. Зелёная, 30-15');
INSERT INTO public."Clients" VALUES (13, 'Григорьев Роман Борисович', '+7-930-123-45-67', 'grigoriev@gmail.com', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Москва, ул. Центральная, 5-8');
INSERT INTO public."Clients" VALUES (14, 'Фёдорова Кристина Алексеевна', '+7-931-234-56-78', 'fedorova@yandex.ru', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Екатеринбург, ул. Луговая, 14-3');
INSERT INTO public."Clients" VALUES (15, 'Николаев Артём Дмитриевич', '+7-932-345-67-89', 'nikolaev@mail.ru', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Москва, ул. Новая, 9-6');
INSERT INTO public."Clients" VALUES (16, 'Белова Юлия Сергеевна', '+7-933-456-78-90', 'belova@gmail.com', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Москва, ул. Берёзовая, 21-12');
INSERT INTO public."Clients" VALUES (17, 'Титов Станислав Игоревич', '+7-934-567-89-01', 'titov@yandex.ru', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Самара, ул. Полевая, 6-10');
INSERT INTO public."Clients" VALUES (18, 'Гусева Лидия Петровна', '+7-935-678-90-12', 'guseva@mail.ru', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Москва, ул. Озёрная, 33-1');
INSERT INTO public."Clients" VALUES (19, 'Сорокин Владимир Владимирович', '+7-936-789-01-23', 'sorokin@gmail.com', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Ростов-на-Дону, ул. Солнечная, 11-5');
INSERT INTO public."Clients" VALUES (20, 'Карпова Евгения Олеговна', '+7-937-890-12-34', 'karpova@yandex.ru', '$2a$11$K4YfGqJ1e4YHIzO3vT0LFOaQ7mCJXnMHGjk.p0WPTRx5H8lGxLkfK', 'г. Москва, ул. Весенняя, 4-9');
INSERT INTO public."Clients" VALUES (21, 'Смирнов Илья Никитич', '+79003451212', 'smirnov@gmail.com', '', 'г. Томск, ул. Ленина, 90');
INSERT INTO public."Clients" VALUES (22, 'Смирной Илья Сергеевич', '+89003456767', 'ilia@gmail.com', '', 'г. Москва, ул. Ленина, 100');
INSERT INTO public."Clients" VALUES (23, 'Смирнов Илья Сергеевич', '+79532007878', 'iliasmirnov@gmail.com', '$2a$11$It0/evZrVcItBhjIAJDo2uZXSN8/S2/Zg8H/x0stll1zhS3ZASnYm', NULL);


--
-- Data for Name: Positions; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."Positions" VALUES (1, 'Директор');
INSERT INTO public."Positions" VALUES (2, 'Менеджер');
INSERT INTO public."Positions" VALUES (3, 'Продавец');
INSERT INTO public."Positions" VALUES (4, 'Кладовщик');
INSERT INTO public."Positions" VALUES (5, 'Бухгалтер');


--
-- Data for Name: Employees; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."Employees" VALUES (1, 1, 'Волков Алексей Петрович', '+7-901-111-11-11', 'volkov@bookstore.ru', 'volkov_a', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (2, 2, 'Соколова Марина Игоревна', '+7-902-222-22-22', 'sokolova@bookstore.ru', 'sokolova_m', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (3, 2, 'Морозов Дмитрий Сергеевич', '+7-903-333-33-33', 'morozov@bookstore.ru', 'morozov_d', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (4, 3, 'Фёдорова Елена Владимировна', '+7-904-444-44-44', 'fedorova@bookstore.ru', 'fedorova_e', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (5, 3, 'Иванов Сергей Николаевич', '+7-905-555-55-55', 'ivanov_s@bookstore.ru', 'ivanov_s', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (6, 3, 'Павлова Ольга Дмитриевна', '+7-906-666-66-66', 'pavlova@bookstore.ru', 'pavlova_o', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (7, 3, 'Титов Николай Алексеевич', '+7-907-777-77-77', 'titov@bookstore.ru', 'titov_n', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (8, 4, 'Григорьева Татьяна Викторовна', '+7-908-888-88-88', 'grigorieva@bookstore.ru', 'grigorieva_t', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (9, 4, 'Белов Андрей Михайлович', '+7-909-999-99-99', 'belov@bookstore.ru', 'belov_a', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (10, 4, 'Зайцева Ирина Павловна', '+7-910-101-01-01', 'zaitseva@bookstore.ru', 'zaitseva_i', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (11, 5, 'Кузнецов Виктор Степанович', '+7-911-111-12-12', 'kuznetsov@bookstore.ru', 'kuznetsov_v', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (12, 2, 'Воробьёва Наталья Александровна', '+7-912-121-13-13', 'vorobieva@bookstore.ru', 'vorobieva_n', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (13, 1, 'Яковлев Борис Аркадьевич', '+7-913-131-14-14', 'yakovlev@bookstore.ru', 'yakovlev_b', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (14, 3, 'Романова Светлана Олеговна', '+7-914-141-15-15', 'romanova@bookstore.ru', 'romanova_s', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (15, 3, 'Орлов Михаил Борисович', '+7-915-151-16-16', 'orlov@bookstore.ru', 'orlov_m', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (16, 4, 'Киселёва Анна Сергеевна', '+7-916-161-17-17', 'kiselyova@bookstore.ru', 'kiselyova_a', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (17, 5, 'Сорокин Павел Валерьевич', '+7-917-171-18-18', 'sorokin@bookstore.ru', 'sorokin_p', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (18, 2, 'Антонова Галина Ивановна', '+7-918-181-19-19', 'antonova@bookstore.ru', 'antonova_g', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (19, 3, 'Филиппов Илья Андреевич', '+7-919-191-20-20', 'filippov@bookstore.ru', 'filippov_i', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');
INSERT INTO public."Employees" VALUES (20, 4, 'Макарова Дарья Евгеньевна', '+7-920-202-21-21', 'makarova@bookstore.ru', 'makarova_d', '$2a$11$BkajqnrdXvF64.v3IdQGpOSVM6eOwBdtBFnk3ZUIv9AK29Zu4VkIa');


--
-- Data for Name: CustomerOrders; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."CustomerOrders" VALUES (1, 1, 2, '2025-10-01', 1400.00, 'завершён');
INSERT INTO public."CustomerOrders" VALUES (2, 2, 2, '2025-10-03', 450.00, 'завершён');
INSERT INTO public."CustomerOrders" VALUES (3, 3, 3, '2025-10-05', 750.00, 'отгружен');
INSERT INTO public."CustomerOrders" VALUES (4, 4, 5, '2025-10-06', 1200.00, 'завершён');
INSERT INTO public."CustomerOrders" VALUES (5, 5, 5, '2025-10-07', 520.00, 'отгружен');
INSERT INTO public."CustomerOrders" VALUES (6, 6, 6, '2025-10-08', 900.00, 'завершён');
INSERT INTO public."CustomerOrders" VALUES (7, 7, 6, '2025-10-09', 380.00, 'подтверждён');
INSERT INTO public."CustomerOrders" VALUES (8, 8, 3, '2025-10-10', 1760.00, 'завершён');
INSERT INTO public."CustomerOrders" VALUES (9, 9, 7, '2025-10-11', 640.00, 'отгружен');
INSERT INTO public."CustomerOrders" VALUES (10, 10, 5, '2025-10-12', 1100.00, 'завершён');
INSERT INTO public."CustomerOrders" VALUES (11, 11, 6, '2025-10-13', 430.00, 'подтверждён');
INSERT INTO public."CustomerOrders" VALUES (12, 12, 7, '2025-10-14', 820.00, 'новый');
INSERT INTO public."CustomerOrders" VALUES (13, 13, 2, '2025-10-15', 1500.00, 'завершён');
INSERT INTO public."CustomerOrders" VALUES (14, 14, 3, '2025-10-16', 300.00, 'отгружен');
INSERT INTO public."CustomerOrders" VALUES (15, 15, 5, '2025-10-17', 960.00, 'завершён');
INSERT INTO public."CustomerOrders" VALUES (16, 16, 6, '2025-10-18', 580.00, 'отгружен');
INSERT INTO public."CustomerOrders" VALUES (17, 17, 7, '2025-10-19', 1250.00, 'подтверждён');
INSERT INTO public."CustomerOrders" VALUES (18, 18, 5, '2025-10-20', 710.00, 'завершён');
INSERT INTO public."CustomerOrders" VALUES (19, 19, 6, '2025-10-21', 890.00, 'новый');
INSERT INTO public."CustomerOrders" VALUES (20, 20, 3, '2025-10-22', 1050.00, 'отгружен');
INSERT INTO public."CustomerOrders" VALUES (21, 21, 18, '2026-06-11', 580.00, 'новый');
INSERT INTO public."CustomerOrders" VALUES (22, 22, 18, '2026-06-11', 420.00, 'новый');
INSERT INTO public."CustomerOrders" VALUES (23, 23, 18, '2026-06-11', 550.00, 'новый');
INSERT INTO public."CustomerOrders" VALUES (24, 23, 18, '2026-06-11', 550.00, 'новый');


--
-- Data for Name: OperationTypes; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."OperationTypes" VALUES (1, 'Поступление');
INSERT INTO public."OperationTypes" VALUES (2, 'Списание');
INSERT INTO public."OperationTypes" VALUES (3, 'Возврат поставщику');
INSERT INTO public."OperationTypes" VALUES (4, 'Возврат от клиента');
INSERT INTO public."OperationTypes" VALUES (5, 'Инвентаризация');


--
-- Data for Name: OrderItems; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."OrderItems" VALUES (1, 1, 1, 1, 650.00, 650.00);
INSERT INTO public."OrderItems" VALUES (2, 1, 5, 1, 550.00, 550.00);
INSERT INTO public."OrderItems" VALUES (3, 1, 6, 1, 350.00, 200.00);
INSERT INTO public."OrderItems" VALUES (4, 2, 2, 1, 450.00, 450.00);
INSERT INTO public."OrderItems" VALUES (5, 3, 4, 1, 750.00, 750.00);
INSERT INTO public."OrderItems" VALUES (6, 4, 3, 1, 950.00, 950.00);
INSERT INTO public."OrderItems" VALUES (7, 4, 18, 1, 250.00, 250.00);
INSERT INTO public."OrderItems" VALUES (8, 5, 11, 1, 520.00, 520.00);
INSERT INTO public."OrderItems" VALUES (9, 6, 7, 2, 400.00, 800.00);
INSERT INTO public."OrderItems" VALUES (10, 6, 19, 1, 100.00, 100.00);
INSERT INTO public."OrderItems" VALUES (11, 7, 20, 1, 380.00, 380.00);
INSERT INTO public."OrderItems" VALUES (12, 8, 4, 1, 750.00, 750.00);
INSERT INTO public."OrderItems" VALUES (13, 8, 10, 1, 380.00, 380.00);
INSERT INTO public."OrderItems" VALUES (14, 8, 15, 1, 410.00, 410.00);
INSERT INTO public."OrderItems" VALUES (15, 8, 6, 1, 220.00, 220.00);
INSERT INTO public."OrderItems" VALUES (16, 9, 12, 1, 580.00, 580.00);
INSERT INTO public."OrderItems" VALUES (17, 9, 20, 1, 60.00, 60.00);
INSERT INTO public."OrderItems" VALUES (18, 10, 8, 1, 600.00, 600.00);
INSERT INTO public."OrderItems" VALUES (19, 10, 17, 1, 370.00, 370.00);
INSERT INTO public."OrderItems" VALUES (20, 10, 14, 1, 130.00, 130.00);
INSERT INTO public."OrderItems" VALUES (21, 21, 12, 1, 580.00, 580.00);
INSERT INTO public."OrderItems" VALUES (22, 22, 9, 1, 420.00, 420.00);
INSERT INTO public."OrderItems" VALUES (23, 23, 5, 1, 550.00, 550.00);
INSERT INTO public."OrderItems" VALUES (24, 24, 5, 1, 550.00, 550.00);


--
-- Data for Name: Suppliers; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."Suppliers" VALUES (1, 'ООО «Книжный мир»', '+7-495-111-11-11', 'info@knigamir.ru', 'г. Москва, ул. Тверская, 15');
INSERT INTO public."Suppliers" VALUES (2, 'ИП Петров И.С.', '+7-495-222-22-22', 'petrov@books.ru', 'г. Москва, ул. Арбат, 20');
INSERT INTO public."Suppliers" VALUES (3, 'АО «Мир книг»', '+7-495-333-33-33', 'sales@bookworld.ru', 'г. Москва, Ленинский пр-т, 50');
INSERT INTO public."Suppliers" VALUES (4, 'ООО «Литера Плюс»', '+7-495-444-44-44', 'order@literaplus.ru', 'г. Москва, ул. Бауманская, 8');
INSERT INTO public."Suppliers" VALUES (5, '«Печатное распространение»', '+7-495-555-55-55', 'info@printdist.ru', 'г. Москва, Варшавское ш., 120');
INSERT INTO public."Suppliers" VALUES (6, 'ООО «КнигаСервис»', '+7-495-666-66-66', 'support@knigaserv.ru', 'г. Москва, ул. Профсоюзная, 25');
INSERT INTO public."Suppliers" VALUES (7, 'Дом чтения', '+7-495-777-77-77', 'manager@readinghouse.ru', 'г. Москва, пр. Мира, 33');
INSERT INTO public."Suppliers" VALUES (8, 'ООО «БукЛогист»', '+7-495-888-88-88', 'logist@booklogist.ru', 'г. Москва, Рязанский пр-т, 10');
INSERT INTO public."Suppliers" VALUES (9, 'Издательский альянс', '+7-495-999-99-99', 'contact@puballiance.ru', 'г. Москва, Новый Арбат, 15');
INSERT INTO public."Suppliers" VALUES (10, 'ООО «СпринтБук»', '+7-496-111-11-11', 'sales@sprintbook.ru', 'г. Мытищи, ул. Мира, 5');
INSERT INTO public."Suppliers" VALUES (11, 'Мир книг', '+7-496-222-22-22', 'info@worldofbooks.ru', 'г. Королёв, ул. Пионерская, 12');
INSERT INTO public."Suppliers" VALUES (12, 'ООО «Библиофил»', '+7-496-333-33-33', 'order@bibliophile.ru', 'г. Санкт-Петербург, Невский пр-т, 45');
INSERT INTO public."Suppliers" VALUES (13, 'Северное сияние', '+7-812-111-11-11', 'info@northlights.ru', 'г. Санкт-Петербург, Литейный пр-т, 20');
INSERT INTO public."Suppliers" VALUES (14, 'Книжная гавань', '+7-812-222-22-22', 'sales@bookharbor.ru', 'г. Санкт-Петербург, ул. Садовая, 15');
INSERT INTO public."Suppliers" VALUES (15, 'Сибирское книгораспространение', '+7-383-111-11-11', 'info@sibbook.ru', 'г. Новосибирск, Красный пр-т, 30');
INSERT INTO public."Suppliers" VALUES (16, 'Уральский книжный центр', '+7-343-111-11-11', 'sales@uralbook.ru', 'г. Екатеринбург, пр. Ленина, 55');
INSERT INTO public."Suppliers" VALUES (17, 'Волжская пресса', '+7-846-111-11-11', 'info@volgapress.ru', 'г. Самара, Московское ш., 18');
INSERT INTO public."Suppliers" VALUES (18, 'Донская книжная торговля', '+7-863-111-11-11', 'order@donbook.ru', 'г. Ростов-на-Дону, Будённовский пр-т, 40');
INSERT INTO public."Suppliers" VALUES (19, 'Дальневосточная печать', '+7-423-111-11-11', 'info@fareastprint.ru', 'г. Владивосток, Океанский пр-т, 10');
INSERT INTO public."Suppliers" VALUES (20, 'Кавказский книжный альянс', '+7-861-111-11-11', 'contact@kavkazbook.ru', 'г. Краснодар, ул. Красных Партизан, 22');


--
-- Data for Name: Supplies; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."Supplies" VALUES (1, 1, 4, '2025-09-28', 12000.00, 'получен');
INSERT INTO public."Supplies" VALUES (2, 2, 4, '2025-10-02', 8500.00, 'получен');
INSERT INTO public."Supplies" VALUES (3, 3, 8, '2025-10-05', 15000.00, 'получен');
INSERT INTO public."Supplies" VALUES (4, 4, 9, '2025-10-07', 7600.00, 'получен');
INSERT INTO public."Supplies" VALUES (5, 5, 10, '2025-10-08', 9400.00, 'получен');
INSERT INTO public."Supplies" VALUES (6, 6, 16, '2025-10-10', 11200.00, 'получен');
INSERT INTO public."Supplies" VALUES (7, 7, 4, '2025-10-12', 6800.00, 'в пути');
INSERT INTO public."Supplies" VALUES (8, 8, 8, '2025-10-13', 14300.00, 'в пути');
INSERT INTO public."Supplies" VALUES (9, 9, 9, '2025-10-14', 5200.00, 'получен');
INSERT INTO public."Supplies" VALUES (10, 10, 10, '2025-10-15', 8800.00, 'в пути');
INSERT INTO public."Supplies" VALUES (11, 11, 16, '2025-10-16', 17100.00, 'получен');
INSERT INTO public."Supplies" VALUES (12, 12, 4, '2025-10-17', 6400.00, 'заказан');
INSERT INTO public."Supplies" VALUES (13, 13, 8, '2025-10-18', 9500.00, 'заказан');
INSERT INTO public."Supplies" VALUES (14, 14, 9, '2025-10-19', 12300.00, 'в пути');
INSERT INTO public."Supplies" VALUES (15, 15, 10, '2025-10-20', 7200.00, 'заказан');
INSERT INTO public."Supplies" VALUES (16, 16, 16, '2025-10-21', 10500.00, 'получен');
INSERT INTO public."Supplies" VALUES (17, 1, 4, '2025-10-22', 8100.00, 'заказан');
INSERT INTO public."Supplies" VALUES (18, 3, 8, '2025-10-23', 13600.00, 'в пути');
INSERT INTO public."Supplies" VALUES (19, 5, 9, '2025-10-24', 4900.00, 'заказан');
INSERT INTO public."Supplies" VALUES (20, 7, 10, '2025-10-25', 11400.00, 'заказан');


--
-- Data for Name: SupplyItems; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."SupplyItems" VALUES (1, 1, 1, 20, 400.00, 8000.00);
INSERT INTO public."SupplyItems" VALUES (2, 1, 4, 10, 400.00, 4000.00);
INSERT INTO public."SupplyItems" VALUES (3, 2, 2, 15, 280.00, 4200.00);
INSERT INTO public."SupplyItems" VALUES (4, 2, 9, 12, 260.00, 3120.00);
INSERT INTO public."SupplyItems" VALUES (5, 2, 17, 5, 220.00, 1100.00);
INSERT INTO public."SupplyItems" VALUES (6, 3, 3, 8, 600.00, 4800.00);
INSERT INTO public."SupplyItems" VALUES (7, 3, 12, 10, 360.00, 3600.00);
INSERT INTO public."SupplyItems" VALUES (8, 3, 8, 9, 380.00, 3420.00);
INSERT INTO public."SupplyItems" VALUES (9, 3, 16, 8, 300.00, 2400.00);
INSERT INTO public."SupplyItems" VALUES (10, 4, 10, 20, 220.00, 4400.00);
INSERT INTO public."SupplyItems" VALUES (11, 4, 14, 10, 270.00, 2700.00);
INSERT INTO public."SupplyItems" VALUES (12, 5, 7, 15, 250.00, 3750.00);
INSERT INTO public."SupplyItems" VALUES (13, 5, 18, 10, 310.00, 3100.00);
INSERT INTO public."SupplyItems" VALUES (14, 5, 11, 6, 320.00, 1920.00);
INSERT INTO public."SupplyItems" VALUES (15, 6, 5, 12, 350.00, 4200.00);
INSERT INTO public."SupplyItems" VALUES (16, 6, 6, 15, 200.00, 3000.00);
INSERT INTO public."SupplyItems" VALUES (17, 6, 19, 14, 260.00, 3640.00);
INSERT INTO public."SupplyItems" VALUES (18, 7, 13, 20, 180.00, 3600.00);
INSERT INTO public."SupplyItems" VALUES (19, 7, 20, 10, 200.00, 2000.00);
INSERT INTO public."SupplyItems" VALUES (20, 8, 15, 12, 250.00, 3000.00);


--
-- Data for Name: WarehouseOperations; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."WarehouseOperations" VALUES (1, 1, 4, 1, 20, '2026-06-11', 'Поставка №1 от ООО «Книжный мир»');
INSERT INTO public."WarehouseOperations" VALUES (2, 4, 4, 1, 10, '2026-06-11', 'Поставка №1 от ООО «Книжный мир»');
INSERT INTO public."WarehouseOperations" VALUES (3, 1, 2, 2, 1, '2026-06-11', 'Продажа по заказу №1');
INSERT INTO public."WarehouseOperations" VALUES (4, 5, 2, 2, 1, '2026-06-11', 'Продажа по заказу №1');
INSERT INTO public."WarehouseOperations" VALUES (5, 6, 2, 2, 1, '2026-06-11', 'Продажа по заказу №1');
INSERT INTO public."WarehouseOperations" VALUES (6, 2, 2, 2, 1, '2026-06-11', 'Продажа по заказу №2');
INSERT INTO public."WarehouseOperations" VALUES (7, 4, 3, 2, 1, '2026-06-11', 'Продажа по заказу №3');
INSERT INTO public."WarehouseOperations" VALUES (8, 2, 4, 1, 15, '2026-06-11', 'Поставка №2 от ИП Петров И.С.');
INSERT INTO public."WarehouseOperations" VALUES (9, 9, 4, 1, 12, '2026-06-11', 'Поставка №2 от ИП Петров И.С.');
INSERT INTO public."WarehouseOperations" VALUES (10, 3, 8, 1, 8, '2026-06-11', 'Поставка №3 от АО «Мир книг»');
INSERT INTO public."WarehouseOperations" VALUES (11, 7, 8, 2, 2, '2026-06-11', 'Повреждено при транспортировке');
INSERT INTO public."WarehouseOperations" VALUES (12, 16, 16, 4, 1, '2026-06-11', 'Возврат от клиента бракованного экземпляра');
INSERT INTO public."WarehouseOperations" VALUES (13, 13, 10, 1, 20, '2026-06-11', 'Поставка №7 от «Дом чтения»');
INSERT INTO public."WarehouseOperations" VALUES (14, 20, 10, 1, 10, '2026-06-11', 'Поставка №7 от «Дом чтения»');
INSERT INTO public."WarehouseOperations" VALUES (15, 15, 16, 5, 0, '2026-06-11', 'Проведена ежегодная инвентаризация');
INSERT INTO public."WarehouseOperations" VALUES (16, 18, 4, 3, 3, '2026-06-11', 'Возврат поставщику из-за брака');
INSERT INTO public."WarehouseOperations" VALUES (17, 10, 9, 1, 20, '2026-06-11', 'Поставка №4 от ООО «Литера Плюс»');
INSERT INTO public."WarehouseOperations" VALUES (18, 5, 16, 1, 12, '2026-06-11', 'Поставка №6 от ООО «КнигаСервис»');
INSERT INTO public."WarehouseOperations" VALUES (19, 12, 9, 2, 1, '2026-06-11', 'Продажа по заказу №9');
INSERT INTO public."WarehouseOperations" VALUES (20, 8, 8, 1, 9, '2026-06-11', 'Поставка №3 от АО «Мир книг»');


--
-- Name: Books_BookId_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."Books_BookId_seq"', 21, true);


--
-- Name: Clients_ClientId_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."Clients_ClientId_seq"', 23, true);


--
-- Name: CustomerOrders_OrderId_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."CustomerOrders_OrderId_seq"', 24, true);


--
-- Name: Employees_EmployeeId_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."Employees_EmployeeId_seq"', 20, true);


--
-- Name: OperationTypes_OperationTypeId_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."OperationTypes_OperationTypeId_seq"', 1, false);


--
-- Name: OrderItems_OrderItemId_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."OrderItems_OrderItemId_seq"', 24, true);


--
-- Name: Positions_PositionId_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."Positions_PositionId_seq"', 1, false);


--
-- Name: Suppliers_SupplierId_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."Suppliers_SupplierId_seq"', 20, true);


--
-- Name: Supplies_SupplyId_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."Supplies_SupplyId_seq"', 20, true);


--
-- Name: SupplyItems_SupplyItemId_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."SupplyItems_SupplyItemId_seq"', 20, true);


--
-- Name: WarehouseOperations_OperationId_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."WarehouseOperations_OperationId_seq"', 20, true);


--
-- PostgreSQL database dump complete
--

\unrestrict rCnSbrWltenCaVlzvYc5C4K58hwmI5WNQpprmKRkGJ8GOTU3VKy9t5gKbhDeK79


