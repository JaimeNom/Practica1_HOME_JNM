CREATE DATABASE IF NOT EXISTS catalogo_videojuegos
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE catalogo_videojuegos;

DROP TABLE IF EXISTS Juegos;
DROP TABLE IF EXISTS Usuarios;

CREATE TABLE Usuarios (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre_usuario VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL
);

INSERT INTO Usuarios (nombre_usuario, password) VALUES
('admin', '1234'),
('gamer', 'portal2026'),
('profesor', 'apto2026');

CREATE TABLE Juegos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    titulo VARCHAR(100) NOT NULL,
    plataforma VARCHAR(50) NOT NULL,
    precio DECIMAL(10,2) NOT NULL,
    caratula_url VARCHAR(500) NOT NULL
);

INSERT INTO Juegos (titulo, plataforma, precio, caratula_url) VALUES
('Cyberpunk 2077', 'PC / PS5', 59.99, 'https://images.unsplash.com/photo-1542751371-adc38448a05e?w=400'),
('Elden Ring', 'PC / Xbox / PS5', 69.99, 'https://images.unsplash.com/photo-1511512578047-dfb367046420?w=400'),
('Forza Horizon 5', 'PC / Xbox', 49.99, 'https://images.unsplash.com/photo-1550745165-9bc0b252726f?w=400'),
('God of War Ragnarok', 'PS5 / PC', 64.99, 'https://images.unsplash.com/photo-1538481199705-c710c4e965fc?w=400'),
('Red Dead Redemption 2', 'PC / PS4', 39.99, 'https://images.unsplash.com/photo-1552820728-8b83bb6b773f?w=400'),
('The Witcher 3', 'PC / PS5', 29.99, 'https://images.unsplash.com/photo-1542751371-adc38448a05e?w=400');
('Hollow Knight', 'PC / Switch', 14.99, 'https://images.unsplash.com/photo-1612287230202-1ff1d85d1bdf?w=400');