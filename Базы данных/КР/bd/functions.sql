-- Хранимые функции обработки данных
-- Выполнять после schema.sql: psql -U postgres -d postgres -f functions.sql

SET client_encoding = 'UTF8';

-- Список заблокированных клиентов
CREATE OR REPLACE FUNCTION get_blocked_clients()
RETURNS TABLE (cl_id integer, name varchar(60), phone char(10), status varchar(20)) AS $$
    SELECT c.cl_id, c.name, c.phone, c.status
    FROM client c
    WHERE c.status = 'Заблокирован'
    ORDER BY c.name;
$$ LANGUAGE sql STABLE;

-- Список СИМ, требующих ремонта
CREATE OR REPLACE FUNCTION get_vehicles_for_repair()
RETURNS TABLE (vh_id integer, number varchar(60), type_name varchar(60),
               details varchar(60), price integer, status varchar(20)) AS $$
    SELECT v.vh_id, v.number, t.name, r.details, r.price, r.status
    FROM repair_request r
    JOIN vehicle v ON v.vh_id = r.vh_id
    JOIN type_of_vehicles t ON t.tv_id = v.type
    WHERE r.status <> 'Отремонтирован'
    ORDER BY v.number;
$$ LANGUAGE sql STABLE;

-- Список договоров с истёкшим сроком действия
CREATE OR REPLACE FUNCTION get_expired_contracts()
RETURNS TABLE (ct_id integer, name varchar(60), start_date date, finish_date date) AS $$
    SELECT c.ct_id, rp.name, c.start_date, c.finish_date
    FROM contract c
    JOIN repair_company rp ON rp.rp_id = c.rp_id
    WHERE c.finish_date < CURRENT_DATE
    ORDER BY c.finish_date;
$$ LANGUAGE sql STABLE;

-- Изменение тарифа на прокат
CREATE OR REPLACE FUNCTION change_tariff(p_tv_id integer, p_tariff integer)
RETURNS void AS $$
BEGIN
    IF p_tariff < 0 THEN
        RAISE EXCEPTION 'Тариф не может быть отрицательным';
    END IF;

    UPDATE type_of_vehicles SET tariff = p_tariff WHERE tv_id = p_tv_id;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Тип СИМ % не найден', p_tv_id;
    END IF;
END;
$$ LANGUAGE plpgsql;

-- Оформление аренды: цена и статус СИМ выставляются триггерами
CREATE OR REPLACE FUNCTION create_rent(p_vh_id integer, p_cl_id integer)
RETURNS integer AS $$
DECLARE
    new_id integer;
BEGIN
    INSERT INTO rent (vh_id, cl_id, date, price)
    VALUES (p_vh_id, p_cl_id, CURRENT_DATE, 0)
    RETURNING rt_id INTO new_id;

    RETURN new_id;
END;
$$ LANGUAGE plpgsql;

-- Возврат СИМ: аренда закрывается, СИМ ставится на указанную площадку
CREATE OR REPLACE FUNCTION return_rent(p_rt_id integer, p_ps_id integer)
RETURNS void AS $$
DECLARE
    v_vh_id integer;
BEGIN
    SELECT vh_id INTO v_vh_id FROM rent WHERE rt_id = p_rt_id;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Аренда % не найдена', p_rt_id;
    END IF;

    UPDATE vehicle
    SET status = 'Доступен', current_place = p_ps_id
    WHERE vh_id = v_vh_id;

    DELETE FROM rent WHERE rt_id = p_rt_id;
END;
$$ LANGUAGE plpgsql;
