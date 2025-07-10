# PatientCare-Management-App 🏥

[![Built with ASP.NET Core](https://img.shields.io/badge/Built%20with-ASP.NET%20Core-6B468E?style=for-the-badge&logo=.net)](https://dotnet.microsoft.com/)
[![Bootstrap 5](https://img.shields.io/badge/UI-Bootstrap%205-7952B3?style=for-the-badge&logo=bootstrap)](https://getbootstrap.com/)

---

## 🌟 Overview

Welcome to **PatientCare-Management-App**! This is a robust and user-friendly web application developed using ASP.NET Core MVC, designed to streamline the management of patient records and associated medical tests. It provides a clean, responsive interface for easy data entry, viewing, editing, and deletion of patient details, along with insightful aggregation summaries.

---

## ✨ Key Features

* **Patient Management:**
    * ➕ Create new patient records with essential details (name, DOB, cost, phone, admission status).
    * 📝 Edit existing patient information, including image uploads.
    * 👁️ View detailed patient profiles.
    * 🗑️ Delete patient records with confirmation.
* **Test Management:**
    * ➕ Add new medical tests.
    * 📝 Edit and delete test definitions.
    * 👁️ View a comprehensive list of available tests.
* **Dynamic Test Association:**
    * Seamlessly link multiple tests to a patient record during creation or editing.
* **Data Aggregation:**
    * 📊 Get quick insights into patient data with aggregated statistics like total, maximum, minimum, and average fees.
* **Modern UI:**
    * Built with **Bootstrap 5** for a responsive, clean, and intuitive user experience across devices.

---

## 🚀 Technologies Used

* **Backend:** ASP.NET Core MVC
* **Database:** (Specify your database here, e.g., SQL Server, SQLite, etc.)
* **Frontend:**
    * HTML5
    * CSS3 (Bootstrap 5)
    * JavaScript (jQuery for AJAX operations)
* **Icons:** Font Awesome

---

## 🛠️ Setup and Installation

Follow these steps to get the project up and running on your local machine:

1.  **Clone the Repository:**
    ```bash
    git clone [https://github.com/habibnstu/PatientCare-Management-App.git](https://github.com/habibnstu/PatientCare-Management-App.git)
    ```
2.  **Navigate to Project Directory:**
    ```bash
    cd PatientCare-Management-App
    ```
3.  **Restore NuGet Packages:**
    ```bash
    dotnet restore
    ```
4.  **Update Database (if using Entity Framework Migrations):**
    ```bash
    dotnet ef database update
    ```
    *(Note: You might need to add initial migrations if not already present, e.g., `dotnet ef migrations add InitialCreate`)*
5.  **Run the Application:**
    ```bash
    dotnet run
    ```
    The application should now be accessible in your web browser, typically at `https://localhost:5001` or `http://localhost:5000`.

---

## 🤝 Contributing

Contributions are welcome! If you have suggestions for improvements or find any issues, please feel free to open an issue or submit a pull request.

---

## 📧 Contact

**Md. Habibur Rahman**
* GitHub: [@habibnstu](https://github.com/habibnstu)
* LinkedIn: [Md. Habibur Rahman](https://www.linkedin.com/in/habibnstu/)

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
