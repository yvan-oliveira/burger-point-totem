-- phpMyAdmin SQL Dump
-- version 6.0.0-dev+20261209.06191e3123
-- https://www.phpmyadmin.net/
--
-- Host: localhost:3306
-- Generation Time: Dec 10, 2026 at 04:57 PM
-- Server version: 12.3.2-MariaDB-log
-- PHP Version: 8.3.30

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `burgerpoint`
--
DROP DATABASE IF EXISTS `burgerpoint`;
CREATE DATABASE `burgerpoint` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_uca1400_ai_ci;
USE `burgerpoint`;

DELIMITER $$
--
-- Procedures
--
DROP PROCEDURE IF EXISTS `sp_inserir_item_pedido`$$
CREATE DEFINER=`admin`@`%` PROCEDURE `sp_inserir_item_pedido` (IN `p_id_pedido` INT, IN `p_id_produto` INT, IN `p_quantidade` INT, IN `p_preco_unitario` DECIMAL(10,2), IN `p_subtotal` DECIMAL(10,2))   BEGIN
    INSERT INTO itens_pedido (
        pedido_id,
        produto_id,
        quantidade,
        preco_unitario,
        subtotal
    )
    VALUES (
        p_id_pedido,
        p_id_produto,
        p_quantidade,
        p_preco_unitario,
        p_subtotal
    );
END$$

DROP PROCEDURE IF EXISTS `sp_inserir_pedido`$$
CREATE DEFINER=`admin`@`%` PROCEDURE `sp_inserir_pedido` (IN `p_data_hora` DATETIME, IN `p_valor_total` DECIMAL(10,2))   BEGIN
    INSERT INTO pedidos (data_hora, valor_total)
    VALUES (p_data_hora, p_valor_total);

    SELECT LAST_INSERT_ID() AS id;
END$$

DROP PROCEDURE IF EXISTS `sp_listar_todos_produtos`$$
CREATE DEFINER=`admin`@`%` PROCEDURE `sp_listar_todos_produtos` ()   BEGIN
	SELECT * FROM produtos;
END$$

DELIMITER ;

-- --------------------------------------------------------

--
-- Table structure for table `itens_pedido`
--
DROP TABLE IF EXISTS `itens_pedido`;
CREATE TABLE `itens_pedido` (
  `id` int(11) NOT NULL,
  `pedido_id` int(11) NOT NULL,
  `produto_id` int(11) NOT NULL,
  `quantidade` int(11) NOT NULL,
  `preco_unitario` decimal(10,2) NOT NULL,
  `subtotal` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- --------------------------------------------------------

--
-- Table structure for table `pedidos`
--
DROP TABLE IF EXISTS `pedidos`;
CREATE TABLE `pedidos` (
  `id` int(11) NOT NULL,
  `data_hora` datetime DEFAULT current_timestamp(),
  `valor_total` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- --------------------------------------------------------

--
-- Table structure for table `produtos`
--
DROP TABLE IF EXISTS `produtos`;
CREATE TABLE `produtos` (
  `id` int(11) NOT NULL,
  `nome` varchar(100) NOT NULL,
  `descricao` varchar(255) NOT NULL,
  `preco` decimal(10,2) NOT NULL,
  `categoria` varchar(50) NOT NULL,
  `imagem_url` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

--
-- Dumping data for table `produtos`
--

INSERT INTO `produtos` (`id`, `nome`, `descricao`, `preco`, `categoria`, `imagem_url`) VALUES
(1, 'Burger clássico', 'Pão, carne, queijo e molho especial.', 24.90, 'Lanches', 'img/burger-classico.png'),
(2, 'Cheeseburger', 'Hambúrguer com queijo derretido.', 19.90, 'Lanches', 'img/cheeseburger.png'),
(3, 'Chicken crispy', 'Frango crocante e molho da casa.', 26.50, 'Lanches', 'img/chicken-crispy.png'),
(4, 'Batata frita', 'Porção individual e crocante.', 12.00, 'Acompanhamentos', 'img/batata-frita.png'),
(5, 'Onion rings', 'Anéis de cebola empanados.', 14.50, 'Acompanhamentos', 'img/onion-rings.png'),
(6, 'Refrigerante', 'Lata 350 ml.', 7.50, 'Bebidas', 'img/refrigerante.png'),
(7, 'Milk-shake', 'Bebida cremosa sabor baunilha.', 16.00, 'Bebidas', 'img/milk-shake.png'),
(8, 'Sorvete', 'Sobremesa gelada.', 9.90, 'Sobremesas', 'img/sorvete.png'),
(9, 'Brownie', 'Brownie de chocolate.', 11.00, 'Sobremesas', 'img/brownie.png'),
(10, 'X-Bacon', 'Pão, dois hambúrgueres, queijo cheddar derretido e bacon crocante.', 29.90, 'Lanches', 'img/x-bacon.png');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `itens_pedido`
--
ALTER TABLE `itens_pedido`
  ADD PRIMARY KEY (`id`),
  ADD KEY `pedido_id` (`pedido_id`),
  ADD KEY `produto_id` (`produto_id`);

--
-- Indexes for table `pedidos`
--
ALTER TABLE `pedidos`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `produtos`
--
ALTER TABLE `produtos`
  ADD PRIMARY KEY (`id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `itens_pedido`
--
ALTER TABLE `itens_pedido`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `pedidos`
--
ALTER TABLE `pedidos`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `produtos`
--
ALTER TABLE `produtos`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `itens_pedido`
--
ALTER TABLE `itens_pedido`
  ADD CONSTRAINT `1` FOREIGN KEY (`pedido_id`) REFERENCES `pedidos` (`id`),
  ADD CONSTRAINT `2` FOREIGN KEY (`produto_id`) REFERENCES `produtos` (`id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
