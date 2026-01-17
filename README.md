# PesaPal RDBMS Challenge

A **simple yet robust production-grade in-memory Relational Database Management System (RDBMS)** built in C#/.NET 10 — and designed with long-term maintainability in mind.

> _"Design and implement a simple relational database management system..."_

✅ **Done — with architectural rigor.**

---


## ✅ What’s Included

- **SQL-like interface**: `CREATE`, `INSERT`, `SELECT`, `UPDATE`, `DELETE`, `JOIN`
- **Core constraints**: Primary Key (`PK`), Unique (`UNIQUE`)
- **Multi-row operations**: `INSERT INTO t VALUES (1,'A'), (2,'B')`
- **Two-table JOINs**: Standard equi-join support
- **Interactive REPL**: Console-based query execution
- **Web UI**: Blazor app with real-time results
- **Scripting**: Multi-statement batches with `;` separation
- **Comments**: `-- ignored during execution`

All built **from scratch** — no external databases or ORMs.

---

## 🏗️ Engineering Approach

This solution follows layered architecture principles to ensure:
- **Separation of concerns**
- **Testable core logic**
- **Shared engine** between REPL and Web UI
- **Extensibility** for future features (e.g., persistence, advanced joins)

The implementation prioritizes correctness, constraint enforcement, and developer experience — not just minimal compliance.

---

## ▶️ How to Run

### Prerequisites
- **Visual Studio 2026** (or VS Code with [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0))
- No additional setup required

### Steps
1. Clone and open `PesaPalRDBMS.sln`
2. Set either project as startup:
   - `RDBMS.UI.Repl` → console experience
   - `RDBMS.UI.Blazor` → web experience
3. Press **Ctrl+F5** to run

### Try the built-in demo script — it exercises full CRUD + constraints + JOINs.

CREATE TABLE users (id INT PK, name TEXT);
INSERT INTO users VALUES (1, 'Alice'), (2, 'Bob');
UPDATE users SET name = 'Alicia' WHERE id = 1;
DELETE FROM users WHERE id = 2;
SELECT * FROM users;

### Basic CRUD

CREATE TABLE products (id INT PK, name TEXT UNIQUE, price INT);
INSERT INTO products VALUES (101, 'Laptop', 150000);
SELECT * FROM products WHERE price > 100000;
UPDATE products SET price = 145000 WHERE id = 101;
DELETE FROM products WHERE id = 101;

### JOIN

CREATE TABLE merchants (id INT PK, name TEXT);
CREATE TABLE sales (id INT PK, merchant_id INT, amount INT);

INSERT INTO merchants VALUES (1, 'Tech Shop');
INSERT INTO sales VALUES (1001, 1, 250000);

SELECT merchants.name, sales.amount 
FROM merchants 
JOIN sales ON merchants.id = sales.merchant_id;


> 💡 Everything is self-contained. No config, no migrations, no dependencies.

---

> _"The ingenuity to develop unorthodox solutions... you must be able to think for yourself."_  

> This submission embodies that standard.