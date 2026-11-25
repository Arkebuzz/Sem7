-- Тестовые данные
-- Выполнять после schema.sql: psql -U postgres -d postgres -f data.sql

SET client_encoding = 'UTF8';

BEGIN;

INSERT INTO employee (name, salary) VALUES
    ('Сидоров Сидор', 40000),
    ('Кузнецова Анна', 45000);

INSERT INTO parking_space (name, number_spaces, em_id) VALUES
    ('Центральная', 20, (SELECT em_id FROM employee WHERE name = 'Сидоров Сидор')),
    ('Парк Победы', 15, (SELECT em_id FROM employee WHERE name = 'Кузнецова Анна'));

INSERT INTO client (name, phone, status) VALUES
    ('Иванов Иван', '9001234567', 'Активен'),
    ('Петров Петр', '9007654321', 'Заблокирован'),
    ('Сидорова Мария', '9001112233', 'Активен');

INSERT INTO type_of_vehicles (name, tariff) VALUES
    ('Электросамокат', 100),
    ('Электровелосипед', 150);

INSERT INTO repair_company (name, inn) VALUES
    ('ООО Ремонт-Сервис', '7701234567'),
    ('ИП Мастер', '7707654321');

INSERT INTO contract (rp_id, start_date, finish_date) VALUES
    ((SELECT rp_id FROM repair_company WHERE inn = '7701234567'),
     CURRENT_DATE - 365, CURRENT_DATE - 1),
    ((SELECT rp_id FROM repair_company WHERE inn = '7701234567'),
     CURRENT_DATE - 30, CURRENT_DATE + 365),
    ((SELECT rp_id FROM repair_company WHERE inn = '7707654321'),
     CURRENT_DATE - 400, CURRENT_DATE - 10);

INSERT INTO vehicle (number, status, mileage, type, current_place) VALUES
    ('S-001', 'Доступен', 500,
     (SELECT tv_id FROM type_of_vehicles WHERE name = 'Электросамокат'),
     (SELECT ps_id FROM parking_space WHERE name = 'Центральная')),
    ('V-001', 'Сломан', 1200,
     (SELECT tv_id FROM type_of_vehicles WHERE name = 'Электровелосипед'),
     (SELECT ps_id FROM parking_space WHERE name = 'Центральная')),
    ('S-002', 'Доступен', 300,
     (SELECT tv_id FROM type_of_vehicles WHERE name = 'Электросамокат'),
     (SELECT ps_id FROM parking_space WHERE name = 'Парк Победы')),
    ('S-003', 'Доступен', 150,
     (SELECT tv_id FROM type_of_vehicles WHERE name = 'Электросамокат'),
     (SELECT ps_id FROM parking_space WHERE name = 'Парк Победы'));

INSERT INTO repair_request (details, price, request_date, status, vh_id, ct_id) VALUES
    ('Не работает двигатель', 5000, CURRENT_DATE - 10, 'Ожидает ремонта',
     (SELECT vh_id FROM vehicle WHERE number = 'V-001'),
     (SELECT ct_id FROM contract WHERE finish_date > CURRENT_DATE ORDER BY finish_date LIMIT 1));

-- Оформление аренды: цена подставится триггером из тарифа, СИМ станет «В аренде»
INSERT INTO rent (vh_id, cl_id, date, price) VALUES
    ((SELECT vh_id FROM vehicle WHERE number = 'S-002'),
     (SELECT cl_id FROM client WHERE phone = '9001234567'),
     CURRENT_DATE, 0);

COMMIT;
