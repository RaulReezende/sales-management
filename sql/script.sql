CREATE DATABASE SalesManagement;
GO

USE SalesManagement;
GO

CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    CPF NVARCHAR(11) UNIQUE NOT NULL,
    RegistrationDate DATETIME DEFAULT GETDATE()
);

CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL
);

CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT NOT NULL,
    OrderDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
);

CREATE TABLE OrderItems (
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);

-- Insert Sample Data
INSERT INTO Customers (Name, CPF, RegistrationDate) VALUES
('John Smith', '12345678901', '2024-01-15T10:30:00'),
('Maria Garcia', '23456789012', '2024-02-20T14:15:00'),
('Robert Johnson', '34567890123', '2024-03-10T09:45:00'),
('Lisa Brown', '45678901234', '2024-01-25T16:20:00'),
('Michael Davis', '56789012345', '2024-02-05T11:10:00');

INSERT INTO Products (Name, UnitPrice) VALUES
('Laptop', 2500.00),
('Smartphone', 1200.00),
('Tablet', 800.00),
('Monitor', 600.00),
('Keyboard', 150.00);

-- Insert orders with explicit date format
INSERT INTO Orders (CustomerID, OrderDate) VALUES
(1, '2024-03-01T08:00:00'),
(2, '2024-03-02T09:30:00'),
(3, '2024-03-03T10:15:00'),
(4, '2024-03-04T11:45:00'),
(1, '2024-03-05T13:20:00');

INSERT INTO OrderItems (OrderID, ProductID, Quantity, UnitPrice) VALUES
(1, 1, 1, 2500.00),
(1, 3, 2, 800.00),
(2, 2, 1, 1200.00),
(3, 4, 3, 600.00),
(4, 5, 5, 150.00),
(5, 1, 1, 2500.00),
(5, 2, 1, 1200.00);

