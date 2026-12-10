

create database restaurant_management_sys_db;
use restaurant_management_sys_db;

--parent-tb
create table catgory_tb(
id int primary key identity(1,1),
names varchar(30)
);

create table customer_tb(
id int primary key identity(1,1),
names varchar(30),
phone varchar(13)
);

create table user_tb(
id int primary key identity(1,1),
username varchar(30),
passwords varchar(30)
);



--child-tb
create table product_tb(
id int primary key identity(1,1),
category_fk int,
foreign key(category_fk) references catgory_tb(id),
names varchar(40),
descriptions varchar(100),
price int,
is_available bit
);


create table order_tb(
id int primary key identity(1,1),
user_fk int,
foreign key(user_fk) references user_tb(id),
customer_fk int,
foreign key(customer_fk) references customer_tb(id),
subtotal int,
discount int,
servicetax int,
grandtotal int,
order_status bit,
order_date datetime
);


create table payments_tb(
id int primary key identity(1,1),
order_fk int,
foreign key(order_fk) references order_tb(id),
method varchar(40),
amount int,
dates datetime,
paystatus bit
);


create table order_detail_tb(
id int primary key identity(1,1),
order_fk int,
foreign key(order_fk) references order_tb(id),
product_fk int,
foreign key(product_fk) references product_tb(id),
quantity int,
price int

);

create table inventory_transaction_tb(
id int primary key identity(1,1),
product_fk int,
foreign key(product_fk) references product_tb(id),
user_fk int,
foreign key(user_fk) references user_tb(id),
quantity int,
inv_type varchar(30),
dates datetime

);


select * from catgory_tb;
INSERT INTO catgory_tb (names)
VALUES
('Biryani'),
('Pulao'),
('Karahi'),
('Handi'),
('BBQ'),
('Tikka'),
('Kebab'),
('Nihari'),
('Haleem'),
('Hareesa'),
('Korma'),
('Qeema'),
('Daal'),
('Sabzi'),
('Desi Salan'),
('Roti & Naan'),
('Paratha'),
('Breakfast'),
('Nashta'),
('Chinese'),
('Fast Food'),
('Burgers'),
('Pizza'),
('Rolls & Shawarma'),
('Sandwiches'),
('Seafood'),
('Rice'),
('Soups'),
('Salads'),
('Chaat'),
('Samosa & Pakora'),
('Desserts'),
('Mithai'),
('Ice Cream'),
('Cold Drinks'),
('Fresh Juices'),
('Lassi'),
('Tea & Coffee');





select * from customer_tb;
select * from user_tb;

select * from product_tb;
select * from product_tb inner join catgory_tb on product_tb.category_fk = catgory_tb.id;
INSERT INTO product_tb
(category_fk, names, descriptions, price, is_available)
VALUES

(1, 'Chicken Biryani', 'Traditional Pakistani chicken biryani', 350, 1),
(1, 'Beef Biryani', 'Spicy beef biryani with aromatic rice', 450, 1),
(1, 'Mutton Biryani', 'Delicious mutton biryani with special spices', 550, 1),
(1, 'Sindhi Biryani', 'Authentic spicy Sindhi biryani', 400, 1),


(2, 'Chicken Pulao', 'Traditional chicken pulao', 350, 1),
(2, 'Beef Pulao', 'Beef pulao with aromatic rice', 450, 1),


(3, 'Chicken Karahi', 'Traditional Pakistani chicken karahi', 1200, 1),
(3, 'Mutton Karahi', 'Fresh mutton cooked in desi spices', 2200, 1),
(3, 'White Chicken Karahi', 'Creamy white chicken karahi', 1400, 1),


(4, 'Chicken Handi', 'Creamy chicken handi with spices', 1300, 1),
(4, 'Makhni Handi', 'Rich creamy butter chicken handi', 1500, 1),


(5, 'Chicken Tikka', 'Grilled chicken tikka with spices', 350, 1),
(5, 'Malai Boti', 'Creamy grilled chicken malai boti', 500, 1),
(5, 'Seekh Kebab', 'Traditional beef seekh kebab', 400, 1),

(6, 'Leg Piece Tikka', 'Spicy grilled chicken leg piece', 450, 1),
(6, 'Chest Piece Tikka', 'Grilled chicken chest piece', 500, 1),


(7, 'Chapli Kebab', 'Traditional Peshawari chapli kebab', 300, 1),
(7, 'Shami Kebab', 'Homemade beef shami kebab', 150, 1),


(8, 'Beef Nihari', 'Slow cooked traditional beef nihari', 500, 1),
(8, 'Maghaz Nihari', 'Special beef nihari with brain', 750, 1),


(9, 'Beef Haleem', 'Traditional beef haleem with lentils', 350, 1),
(9, 'Chicken Haleem', 'Delicious chicken haleem', 300, 1),


(13, 'Daal Chawal', 'Yellow lentils served with steamed rice', 250, 1),
(13, 'Daal Mash', 'Traditional creamy white lentils', 300, 1),


(16, 'Tandoori Roti', 'Freshly baked tandoori roti', 30, 1),
(16, 'Garlic Naan', 'Fresh naan topped with garlic', 100, 1),
(16, 'Roghni Naan', 'Traditional soft sesame naan', 80, 1),

(21, 'Zinger Burger', 'Crispy chicken fillet burger', 450, 1),
(21, 'Chicken Burger', 'Grilled chicken burger with sauce', 350, 1),
(21, 'Club Sandwich', 'Triple layer chicken club sandwich', 400, 1),

(24, 'Chicken Paratha Roll', 'Spicy chicken paratha roll', 250, 1),
(24, 'Beef Boti Roll', 'Beef boti wrapped in paratha', 300, 1),

(32, 'Gulab Jamun', 'Traditional Pakistani sweet dessert', 150, 1),
(32, 'Kheer', 'Traditional rice pudding', 180, 1),
(32, 'Ras Malai', 'Soft milk dumplings in creamy milk', 220, 1),


(35, 'Pepsi', 'Chilled soft drink 500ml', 120, 1),
(35, '7Up', 'Chilled lemon soft drink 500ml', 120, 1),
(35, 'Mineral Water', 'Mineral drinking water 500ml', 80, 1),

(36, 'Fresh Orange Juice', 'Freshly squeezed orange juice', 200, 1),
(36, 'Mango Juice', 'Fresh mango juice', 250, 1),

(37, 'Sweet Lassi', 'Traditional sweet yogurt drink', 180, 1),
(37, 'Salted Lassi', 'Traditional salted yogurt drink', 150, 1),

(38, 'Doodh Patti', 'Traditional Pakistani milk tea', 100, 1),
(38, 'Green Tea', 'Freshly brewed green tea', 80, 1);




select * from order_tb;
select * from order_detail_tb;
select * from inventory_transaction_tb;
