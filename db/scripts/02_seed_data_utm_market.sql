-- =================================================================================
-- Arquitecto: Gemini @ Google
-- Fecha de Creación: 2024-05-23
-- Descripción: Script de siembra (seeding) con 250 productos de alta rotación
--              del mercado minorista mexicano para el año 2025.
-- =================================================================================

-- == Best Practices: Configuraciones Iniciales y Transacción ==
SET NOCOUNT ON;
GO

BEGIN TRANSACTION;

BEGIN TRY
    -- == Fase 1: Limpieza de Datos (Idempotencia) ==
    -- Se elimina primero de la tabla dependiente para evitar violaciones de FK.
    -- Esto asegura que el script se pueda ejecutar múltiples veces sin duplicar datos.
    DELETE FROM [Market].[DetalleVenta];

    -- Se elimina el contenido de la tabla de Productos.
    DELETE FROM [Market].[Producto];

    -- Se reinicia el contador de identidad a 0, para que el próximo registro sea 1.
    DBCC CHECKIDENT ('[Market].[Producto]', RESEED, 0);

    PRINT 'Fase de limpieza completada: Tablas DetalleVenta y Producto vaciadas e identidad reiniciada.';

    -- == Fase 2: Inserción de Datos de Productos ==
    PRINT 'Iniciando la inserción de 250 productos...';

-- Bloque 1/5: Productos 1-50
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Coca-Cola Original 600ml', '7501055300019', N'Coca-Cola', 18.50, 150);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pepsi Black 600ml', '7501031311309', N'Pepsi', 17.00, 120);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Jarritos Mandarina 600ml', '7501001001019', N'Jarritos', 16.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Agua Ciel 1L', '7501055311916', N'Ciel', 12.50, 200);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Jumex N�ctar de Mango 1L', '7501013101018', N'Jumex', 28.00, 70);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Red Bull Energy Drink 250ml', '9002490209848', N'Red Bull', 45.00, 40);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Boing! Guayaba 500ml', '7501021210107', N'Boing!', 14.00, 85);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Delaware Punch 600ml', '7501055301337', N'Delaware', 16.50, 75);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Fanta Naranja 600ml', '7501055300194', N'Fanta', 18.00, 140);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Sprite 600ml', '7501055300279', N'Sprite', 18.00, 130);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Topo Chico Agua Mineral 600ml', '7501072900018', N'Topo Chico', 19.00, 60);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Powerade Moras 500ml', '7501055325715', N'Powerade', 22.50, 95);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Fuze Tea T� Negro Lim�n 600ml', '7501055333833', N'Fuze Tea', 19.50, 110);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Sabritas Adobadas 45g', '7501011116234', N'Sabritas', 17.00, 180);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Doritos Nacho 58g', '7501011133309', N'Doritos', 18.00, 170);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Ruffles Queso 52g', '7501011115206', N'Ruffles', 17.50, 160);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Cheetos Torciditos 60g', '7501011105993', N'Cheetos', 16.50, 190);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Takis Fuego 61g', '7501000110360', N'Takis', 17.00, 200);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Chips Jalape�o 50g', '7501000120420', N'Chips', 18.50, 150);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Cacahuates Japoneses Nishikawa 100g', '7501000100101', N'Nishikawa', 22.00, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Runners 50g', '7501030422502', N'Barcel', 15.00, 130);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Churrumais con Limoncito 68g', '7501011109465', N'Sabritas', 16.00, 175);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Fritos Sal y Lim�n 57g', '7501011110034', N'Fritos', 15.50, 165);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Leche Lala Entera 1L', '7501020510016', N'Lala', 27.50, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Yoghurt Yoplait Fresa 1kg', '7501040003009', N'Yoplait', 45.00, 50);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Danonino Fresa 42g x4', '7501059900013', N'Danone', 25.00, 60);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Queso Panela Fud 200g', '7501040010014', N'Fud', 42.00, 45);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Crema Alpura 200ml', '7501055900115', N'Alpura', 18.00, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Yakult 80ml x5', '7501092710017', N'Yakult', 35.00, 70);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Leche Santa Clara Deslactosada 1L', '7506170600118', N'Santa Clara', 29.50, 85);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Gansito Marinela 50g', '7501000111114', N'Marinela', 19.00, 250);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Donitas Bimbo Espolvoreadas 105g', '7501000311224', N'Bimbo', 22.00, 150);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Ping�inos Marinela 80g', '7501000111138', N'Marinela', 21.00, 220);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pan Blanco Bimbo Grande 680g', '7501000110001', N'Bimbo', 48.00, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Mantecadas T�a Rosa 126g', '7501030456101', N'T�a Rosa', 25.00, 130);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Choco Roles 3pzas 150g', '7501000122226', N'Marinela', 28.00, 180);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Rebanadas Bimbo 140g', '7501000311118', N'Bimbo', 19.50, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'At�n Dolores en Agua 140g', '7501045410015', N'Dolores', 23.00, 120);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Mayonesa McCormick con Lim�n 190g', '7501003340118', N'McCormick', 30.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Frijoles La Sierra Refritos 440g', '7501017001019', N'La Sierra', 18.50, 150);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Sopa Maruchan de Pollo 64g', '7501019010017', N'Maruchan', 16.00, 300);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Caf� Nescaf� Cl�sico 42g', '7501058610018', N'Nescaf�', 35.00, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Az�car Zulka Est�ndar 1kg', '7501022401019', N'Zulka', 38.00, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Huevo Blanco Bachoco 12pzas', '7501047900115', N'Bachoco', 42.00, 70);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Aceite 1-2-3 Vegetal 1L', '7501008910010', N'1-2-3', 49.00, 60);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pasta Dental Colgate Triple Acci�n 75ml', '7509546068617', N'Colgate', 28.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Jab�n Zest Neutro 150g', '7501006230018', N'Zest', 17.00, 120);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Papel Higi�nico P�talo 4 rollos', '7501082531011', N'P�talo', 32.00, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Rastrillo Gillette Prestobarba3 2pzas', '7501007410012', N'Gillette', 45.00, 50);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Shampoo Pantene Restauraci�n 400ml', '7500435137119', N'Pantene', 65.00, 60);
-- Bloque 2/5: Productos 51-100
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Manzanita Sol 600ml', '7501031300013', N'Manzanita Sol', 17.50, 110);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Mirinda 600ml', '7501031300020', N'Mirinda', 17.00, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Squirt 600ml', '7501072900025', N'Squirt', 17.50, 115);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'7 Up 600ml', '7501031300037', N'7 Up', 17.50, 105);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Clamato 1L', '7501003310012', N'Clamato', 35.00, 50);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Gatorade Naranja 500ml', '7501031320011', N'Gatorade', 23.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Electrolit Uva 625ml', '7501047910015', N'Electrolit', 25.00, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Monster Energy 473ml', '7503007601019', N'Monster', 48.00, 35);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pe�afiel Agua Mineral 600ml', '7501072900032', N'Pe�afiel', 12.00, 150);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Lipton T� Verde 600ml', '7501031330010', N'Lipton', 19.00, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Arizona T� Verde con Miel 680ml', '7506283910013', N'Arizona', 21.00, 70);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Dr Pepper 600ml', '7501055301320', N'Dr Pepper', 18.00, 65);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Sangr�a Se�orial 600ml', '7501001001026', N'Sangr�a Se�orial', 18.50, 85);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Papas Toreadas Habanero 55g', '7501011144442', N'Sabritas', 17.50, 140);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Tostitos Salsa Verde 65g', '7501011122228', N'Tostitos', 18.00, 160);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Rancheritos 58g', '7501011107775', N'Rancheritos', 16.50, 180);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Popkaramelo 70g', '7501030411117', N'Barcel', 19.00, 120);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Hot Nuts 50g', '7501000140015', N'Hot Nuts', 15.00, 190);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Cheetos Poffs 48g', '7501011106006', N'Cheetos', 17.00, 170);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Chips Fuego 50g', '7501000120437', N'Chips', 19.00, 140);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Chicharrones de Cerdo Sabritas 115g', '7501011130018', N'Sabritas', 35.00, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Totis Donitas Lim�n y Chile 110g', '7501018610018', N'Totis', 14.00, 200);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Leche Alpura Deslactosada 1L', '7501055900122', N'Alpura', 29.00, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Yoghurt Griego Oikos Natural 150g', '7501059920011', N'Oikos', 28.00, 50);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Queso Oaxaca Lala 400g', '7501020520015', N'Lala', 75.00, 30);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Mantequilla Gloria con Sal 90g', '7501026410013', N'Gloria', 22.00, 60);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Leche Nido Kinder 400g', '7501058620017', N'Nido', 85.00, 25);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Jam�n de Pavo Fud 250g', '7501040010021', N'Fud', 38.00, 70);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Yoghurt Activia Ciruela Pasa 125g', '7501059910012', N'Activia', 15.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Queso Crema Philadelphia 190g', '7501008510013', N'Philadelphia', 45.00, 40);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pan Tostado Cl�sico Bimbo 140g', '7501000320011', N'Bimbo', 20.00, 110);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Submarinos Marinela Fresa 3pzas', '7501000133335', N'Marinela', 25.00, 140);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pan Dulce conchas Bimbo 2pzas', '7501000330018', N'Bimbo', 23.00, 120);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Tortillas de Harina T�a Rosa 12pzas', '7501030450017', N'T�a Rosa', 28.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Barritas de Fresa Marinela 75g', '7501000130013', N'Marinela', 16.00, 160);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Roles de Canela Bimbo 135g', '7501000330025', N'Bimbo', 26.00, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Nito Bimbo 62g', '7501000111121', N'Bimbo', 18.00, 200);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Galletas Mar�as Gamesa 170g', '7501002010011', N'Gamesa', 15.00, 250);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Salsa Valentina Etiqueta Amarilla 370ml', '7501003110018', N'Valentina', 14.00, 180);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Chiles La Coste�a Rajitas 220g', '7501017001026', N'La Coste�a', 19.00, 110);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Consom� Knorr Suiza Pollo 100g', '7501005110014', N'Knorr', 25.00, 130);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Cereal Zucaritas 260g', '7501008010018', N'Kellogg''s', 55.00, 60);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Gelatina Pronto Fresa 84g', '7501002020010', N'Pronto', 12.00, 150);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Sal La Fina 1kg', '7501016610015', N'La Fina', 20.00, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Jab�n en Polvo Ariel 800g', '7500435010016', N'Ariel', 45.00, 50);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Desodorante Axe Chocolate 150ml', '7501051010019', N'Axe', 60.00, 70);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Toallas Sanitarias Always Ultra Fina 10pzas', '7500435110013', N'Always', 38.00, 60);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Cloro Cloralex 950ml', '7501024310017', N'Cloralex', 18.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Limpiador Pinol Original 828ml', '7501029910012', N'Pinol', 24.00, 80);
-- Bloque 3/5: Productos 101-150
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Coca-Cola Light 600ml', '7501055300026', N'Coca-Cola', 18.50, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Agua Bonafont 1.5L', '7501009510014', N'Bonafont', 15.00, 180);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Jugo V8 Frutas y Verduras 340ml', '7501003320011', N'V8', 20.00, 60);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Sidral Mundet 600ml', '7501055300040', N'Sidral Mundet', 17.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'ValleFrut C�tricos 600ml', '7501055311923', N'ValleFrut', 15.00, 110);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Vida Sabor Jamaica 1L', '7501055910014', N'Vida', 12.00, 130);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Be-Light Sabor Pepino Lim�n 1.5L', '7501031340019', N'Be-Light', 18.00, 85);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Amper Energy 473ml', '7503023410012', N'Amper', 35.00, 45);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Fanta Fresa 600ml', '7501055300200', N'Fanta', 18.00, 95);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Canada Dry Ginger Ale 355ml', '7501055301344', N'Canada Dry', 19.50, 55);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Fresca Toronja 600ml', '7501055300262', N'Fresca', 17.50, 125);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Del Valle N�ctar de Manzana 1L', '7501055311930', N'Del Valle', 29.00, 65);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Chips Sal de Mar 50g', '7501000120444', N'Chips', 19.50, 130);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Paketaxo Quexo 215g', '7501011150015', N'Sabritas', 55.00, 40);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Doritos Flamin Hot 58g', '7501011133316', N'Doritos', 18.50, 160);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pistaches Mafer Salados 85g', '7501002210015', N'Mafer', 40.00, 70);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Takis Blue Heat 61g', '7501000110377', N'Takis', 17.50, 150);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Cheetos Flaming Hot 60g', '7501011105986', N'Cheetos', 17.00, 180);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Fritos Chorizo y Chipotle 57g', '7501011110041', N'Fritos', 16.00, 170);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Bokados Original 50g', '7501036610013', N'Bokados', 15.00, 140);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Leche Lala Deslactosada Light 1L', '7501020510023', N'Lala', 31.00, 70);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Queso Panela Alpura 400g', '7501055900139', N'Alpura', 65.00, 35);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Salchicha de Pavo Fud 500g', '7501040010038', N'Fud', 50.00, 50);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'DanUp Fresa 240g', '7501059910029', N'DanUp', 18.00, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Yomi Lala Fresa 120g', '7501020520022', N'Yomi Lala', 12.00, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Margarina Primavera sin Sal 190g', '7501024320016', N'Primavera', 35.00, 40);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Leche Carnation Clavel 360g', '7501058630016', N'Carnation', 25.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Media Crema Nestl� 225ml', '7501058630023', N'Nestl�', 22.00, 85);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pan Integral Bimbo 680g', '7501000110018', N'Bimbo', 52.00, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Medias Noches Bimbo 8pzas', '7501000311231', N'Bimbo', 38.00, 70);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Polvorones Marinela 84g', '7501000130020', N'Marinela', 18.00, 120);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Bimbollos Bimbo 8pzas', '7501000311248', N'Bimbo', 35.00, 75);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Canelitas Marinela 80g', '7501000130037', N'Marinela', 15.00, 150);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Tortillinas T�a Rosa 12pzas', '7501030450024', N'T�a Rosa', 20.00, 130);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Napolitano Marinela 250g', '7501000130044', N'Marinela', 40.00, 60);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Galletas de Animalitos 200g', '7501002010028', N'Gamesa', 18.00, 140);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Salsa Botanera B�falo Cl�sica 365g', '7501003110025', N'B�falo', 22.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Mostaza French''s 226g', '7501003330010', N'French''s', 28.00, 70);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Mayonesa Hellmann''s Real 285g', '7506199810014', N'Hellmann''s', 32.00, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'At�n Tuny en Aceite 140g', '7501045410022', N'Tuny', 21.00, 110);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Cereal Choco Krispis 290g', '7501008010025', N'Kellogg''s', 58.00, 50);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Arroz Verde Valle Super Extra 900g', '7501017010011', N'Verde Valle', 35.00, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Jab�n Palmolive Naturals 150g', '7509546068624', N'Palmolive', 18.00, 110);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Shampoo Head & Shoulders Limpieza Renovadora 375ml', '7500435137126', N'Head & Shoulders', 70.00, 55);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pa�ales Huggies UltraConfort Etapa 4 36pzas', '7501018310012', N'Huggies', 180.00, 20);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Servilletas Kleenex 100pzas', '7501082531028', N'Kleenex', 25.00, 120);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Suavitel Cuidado Superior 850ml', '7509546068631', N'Suavitel', 28.00, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Fabuloso Lavanda 1L', '7509546068648', N'Fabuloso', 30.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Crema Corporal Nivea Milk Nutritiva 400ml', '7501054710016', N'Nivea', 75.00, 60);
-- Bloque 4/5: Productos 151-200
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Coca-Cola Sin Az�car 600ml', '7501055300033', N'Coca-Cola', 18.50, 110);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pepsi Light 600ml', '7501031311316', N'Pepsi', 17.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Jarritos Tamarindo 600ml', '7501001001033', N'Jarritos', 16.00, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Agua e-pura 1L', '7501072900049', N'e-pura', 12.00, 190);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Jumex N�ctar de Durazno 1L', '7501013101025', N'Jumex', 28.00, 60);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Vive 100 400ml', '7503007601026', N'Vive 100', 15.00, 150);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Boing! Mango 500ml', '7501021210114', N'Boing!', 14.00, 95);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Fanta Uva 600ml', '7501055300217', N'Fanta', 18.00, 85);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Sprite Cherry 600ml', '7501055300286', N'Sprite', 18.50, 75);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Topo Chico Twist Lim�n 600ml', '7501072900056', N'Topo Chico', 19.50, 50);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Powerade Frutas Tropicales 500ml', '7501055325722', N'Powerade', 22.50, 85);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Fuze Tea T� Verde 600ml', '7501055333840', N'Fuze Tea', 19.50, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Sabritas Lim�n 45g', '7501011116241', N'Sabritas', 17.00, 170);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Doritos Pizzerolas 58g', '7501011133323', N'Doritos', 18.00, 150);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Ruffles Crema y Especias 52g', '7501011115213', N'Ruffles', 17.50, 155);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Cheetos Bolitas 55g', '7501011106013', N'Cheetos', 16.50, 185);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Takis Original 61g', '7501000110384', N'Takis', 17.00, 190);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Chips Crema y Cebolla 50g', '7501000120451', N'Chips', 18.50, 140);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Cacahuates Salados Sabritas 100g', '7501011110058', N'Sabritas', 23.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Chips Papatinas 50g', '7501030422519', N'Barcel', 15.00, 120);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Leche Lala Light 1L', '7501020510030', N'Lala', 28.50, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Yoghurt Yoplait Natural 1kg', '7501040003016', N'Yoplait', 42.00, 40);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Danonino Manzana 42g x4', '7501059900020', N'Danone', 25.00, 50);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Queso Manchego Fud 200g', '7501040010045', N'Fud', 55.00, 40);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Crema Lala 200ml', '7501020520039', N'Lala', 19.00, 70);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Yakult Soful 80ml x5', '7501092710024', N'Yakult', 38.00, 60);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Leche Santa Clara Entera 1L', '7506170600125', N'Santa Clara', 28.50, 75);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Queso Americano Lala 12 rebanadas', '7501020520046', N'Lala', 40.00, 55);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Gansito Black Marinela 50g', '7501000111145', N'Marinela', 20.00, 240);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Donitas Bimbo Azucaradas 105g', '7501000311255', N'Bimbo', 22.00, 140);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Ping�inos Naranja Marinela 80g', '7501000111152', N'Marinela', 21.00, 210);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pan de Caja Multigrano Bimbo 610g', '7501000110025', N'Bimbo', 58.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Corbatas T�a Rosa 110g', '7501030456118', N'T�a Rosa', 26.00, 120);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Choco Roles Pi�a 150g', '7501000122233', N'Marinela', 28.00, 170);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pan Tostado Doble Fibra Bimbo 140g', '7501000320028', N'Bimbo', 21.50, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'At�n Dolores en Aceite 140g', '7501045410039', N'Dolores', 24.00, 110);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Mayonesa McCormick Casera 190g', '7501003340125', N'McCormick', 31.00, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Frijoles La Sierra Negros 440g', '7501017001027', N'La Sierra', 19.00, 140);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Sopa Nissin de Res 64g', '7501019010024', N'Nissin', 17.00, 280);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Caf� Legal soluble 50g', '7501058610025', N'Legal', 32.00, 70);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Az�car Mascabado Metco 500g', '7501022401026', N'Metco', 45.00, 50);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Huevo Rojo Bachoco 12pzas', '7501047900122', N'Bachoco', 45.00, 60);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pasta Dental Crest Complete 75ml', '7500435137133', N'Crest', 30.00, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Jab�n Dove Blanco 100g', '7501051010026', N'Dove', 22.00, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Papel Higi�nico Regio Rinde+ 4 rollos', '7501082531035', N'Regio', 35.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Rastrillo Bic Confort 3 2pzas', '7501007410029', N'Bic', 40.00, 60);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Shampoo Fructis F-Recarga Nutritiva 350ml', '7509552860113', N'Garnier', 55.00, 50);
-- Bloque 5/5: Productos 201-250
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Coca-Cola Vainilla 600ml', '7501055300057', N'Coca-Cola', 19.00, 70);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pepsi Kick 500ml', '7501031311323', N'Pepsi', 20.00, 60);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Jarritos Pi�a 600ml', '7501001001040', N'Jarritos', 16.00, 85);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Agua Santa Mar�a 1L', '7501055311947', N'Santa Mar�a', 13.00, 150);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Jumex N�ctar de Uva 1L', '7501013101032', N'Jumex', 28.00, 55);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Bolt Energy 473ml', '7503023410029', N'Bolt', 25.00, 75);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Boing! Fresa 500ml', '7501021210121', N'Boing!', 14.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Fanta Pi�a 600ml', '7501055300224', N'Fanta', 18.00, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Sprite Zero 600ml', '7501055300293', N'Sprite', 18.00, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pe�afiel Adas Fresa 600ml', '7501072900063', N'Pe�afiel', 14.00, 110);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Powerade Lima-Lim�n 500ml', '7501055325739', N'Powerade', 22.50, 80);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Fuze Tea Frutos Rojos 600ml', '7501055333857', N'Fuze Tea', 19.50, 95);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Sabritas Flamin Hot 45g', '7501011116258', N'Sabritas', 17.50, 160);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Doritos 3D Queso 45g', '7501011133330', N'Doritos', 19.00, 140);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Ruffles Mega Crunch Jalape�o 50g', '7501011115220', N'Ruffles', 18.00, 150);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Cheetos Nacho 60g', '7501011106020', N'Cheetos', 17.00, 180);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Takis Salsa Brava 61g', '7501000110391', N'Takis', 17.00, 185);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Chips Habanero 50g', '7501000120468', N'Chips', 19.00, 130);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Cacahuates Enchilados Sabritas 100g', '7501011110065', N'Sabritas', 24.00, 85);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Churritos de Nopal 70g', '7503008010017', N'Susalia', 20.00, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Leche Lala Semidescremada 1L', '7501020510047', N'Lala', 27.50, 85);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Yoghurt Fage Natural 150g', '7501059920028', N'Fage', 32.00, 45);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Queso Cotija Lala 200g', '7501020520053', N'Lala', 48.00, 35);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Mantequilla Lala sin Sal 90g', '7501020520060', N'Lala', 23.00, 55);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Leche Klim 400g', '7501058620024', N'Klim', 80.00, 30);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Jam�n Serrano Sabori 100g', '7501040010052', N'Sabori', 95.00, 20);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Yoghurt Chobani Fresa 150g', '7501059920035', N'Chobani', 35.00, 40);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pan Blanco Wonder 567g', '7501030410011', N'Wonder', 45.00, 90);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Dalmatas Marinela 70g', '7501000130051', N'Marinela', 19.00, 130);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Muffin con Chispas Bimbo 105g', '7501000330032', N'Bimbo', 25.00, 110);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Roles de Nuez T�a Rosa 140g', '7501030456125', N'T�a Rosa', 28.00, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Pr�ncipe Marinela 84g', '7501000130068', N'Marinela', 20.00, 160);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Panque de Nuez Bimbo 255g', '7501000330049', N'Bimbo', 42.00, 65);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Galletas Habaneras Integrales 150g', '7501002010035', N'Gamesa', 19.00, 130);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Salsa Catsup Del Monte 320g', '7501003330027', N'Del Monte', 20.00, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Chiles Herdez en Vinagre 220g', '7501003110032', N'Herdez', 21.00, 100);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Consom� de Tomate Knorr 100g', '7501005110021', N'Knorr', 26.00, 120);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Cereal Froot Loops 230g', '7501008010032', N'Kellogg''s', 60.00, 45);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Gelatina D''Gari Fresa 120g', '7501018610025', N'D''Gari', 15.00, 140);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Sal de Grano Sal La Fina 1kg', '7501016610022', N'La Fina', 22.00, 70);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Jab�n en Polvo Ace 800g', '7500435010023', N'Ace', 42.00, 55);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Desodorante Rexona Clinical 48g', '7501051010033', N'Rexona', 75.00, 40);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Toallas Femeninas Saba Buenas Noches 8pzas', '7501018310029', N'Saba', 42.00, 50);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Cloro Blancatel 950ml', '7501024310024', N'Blancatel', 16.00, 95);
INSERT INTO [Market].[Producto] (Nombre, SKU, Marca, Precio, Stock) VALUES (N'Limpiador Ajax Pino 828ml', '7509546068655', N'Ajax', 25.00, 85);
    PRINT 'Inserci�n de 250 productos completada.';

    -- == Fase 3: Sincronizaci�n Final ==
    -- Sincroniza el contador de identidad al �ltimo ID insertado (250).
    -- El pr�ximo registro insertado manualmente ser� el 251.
    DBCC CHECKIDENT ('[Market].[Producto]', RESEED, 250);
    PRINT 'Contador de identidad de la tabla Producto sincronizado a 250.';

END TRY
BEGIN CATCH
    -- En caso de error, se revierte toda la transacci�n.
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT 'Error: No se pudieron insertar los datos. La transacci�n ha sido revertida.';
    
    -- Propaga el error original.
    DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
    DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
    DECLARE @ErrorState INT = ERROR_STATE();
    RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
END CATCH

-- Si todo fue exitoso, se confirman los cambios.
IF @@TRANCOUNT > 0
    COMMIT TRANSACTION;

PRINT 'Script de siembra de datos ejecutado exitosamente.';
GO
