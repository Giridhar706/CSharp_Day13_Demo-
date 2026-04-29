# 🛒 E-Commerce System using Design Patterns (C#)

## 📌 Overview

This project is a console-based **E-Commerce System** built using **C#** that demonstrates the practical implementation of major **Object-Oriented Design Patterns**.

The goal of this project is to create a system that is:

* Scalable
* Maintainable
* Flexible for future enhancements

---

## 🧠 Design Patterns Implemented

### 🏭 1. Factory Pattern

Used for **dynamic product creation** without exposing object instantiation logic.

➡ Example:

* Electronics
* Clothing

---

### 🎁 2. Decorator Pattern

Used to **add discounts dynamically** without modifying the original product class.

➡ Supports:

* Festival Discount
* Coupon Discount

---

### 💳 3. Strategy Pattern

Used to **handle multiple payment methods** at runtime.

➡ Payment Options:

* UPI
* Credit/Debit Card

---

### 🧱 4. Builder Pattern

Used to **construct complex Order objects step-by-step**.

➡ Handles:

* Adding multiple products
* Calculating total amount

---

### 🔔 5. Observer Pattern

Used to **notify users about order updates**.

➡ Example:

* Customer receives notification after order placement

---

## ⚙️ Features

* ✅ User input-driven system
* ✅ Modular and clean architecture
* ✅ Easy to extend with new products, discounts, and payment methods
* ✅ Follows **SOLID principles**
* ✅ Real-world simulation of an e-commerce workflow

---

## 🛠️ Technologies Used

* Language: **C#**
* Platform: **.NET Console Application**
* IDE: **Visual Studio / VS Code**

---

## 🚀 How to Run

1. Open the project in Visual Studio / VS Code
2. Build the solution
3. Run the program
4. Provide inputs when prompted:

   * Product type
   * Product name
   * Price
   * Discount type
   * Payment method

---

## 📂 Project Structure

```
Program.cs        → Main execution flow
Product.cs        → Factory + Decorator
Payment.cs        → Strategy + Builder + Observer
```

---

## 🔄 Workflow

1. User selects product type → Factory creates object
2. User applies discount → Decorator modifies behavior
3. Order is created → Builder pattern
4. Payment is processed → Strategy pattern
5. Notification is sent → Observer pattern

---

## 📊 Sample Output

```
===== E-Commerce System =====

Enter Product type: Electronics
Enter Product name: Phone
Enter Price: 20000
Apply Discount: festival

--- Order Details ---
Festival Discount Applied
Electronics: Phone, Final Price: 18000
Total Amount: 18000

Choose payment: upi
Paid 18000 using UPI

Giridhar got notification: Order placed successfully!
```

---

## 🎯 Learning Outcomes

* Practical understanding of **Design Patterns**
* Improved **code reusability and flexibility**
* Better separation of concerns
* Hands-on experience with real-world system design

---

## 📌 Future Enhancements

* Add database integration
* Add multiple products in one order
* Implement UI (Web / Desktop)
* Add authentication system

---

## 👩‍💻 Author

Giridhar Gopal

---

## ⭐ Acknowledgment

This project was created as part of a learning exercise to understand **Design Patterns in real-world applications**.
