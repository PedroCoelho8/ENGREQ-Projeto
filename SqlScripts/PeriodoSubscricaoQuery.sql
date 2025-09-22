INSERT INTO public."SubscriptionPeriod" 
("Id", "StartDate", "EndDate", "DeliveryDates")
VALUES 
('3fa85f64-5717-4562-b3fc-2c963f66afa6', 
 '2025-01-01', 
 '2025-03-31', 
 ARRAY['2025-02-01','2025-03-01','2025-03-31']::date[]);

 INSERT INTO public."SubscriptionPeriod" 
("Id", "StartDate", "EndDate", "DeliveryDates")
VALUES 
('5c71f963-d3c3-4f25-9663-f6c928e9761f', 
 '2025-04-01', 
 '2025-06-30', 
 ARRAY['2025-05-01','2025-06-01','2025-06-30']::date[]);
