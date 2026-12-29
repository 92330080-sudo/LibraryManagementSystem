# Test Cases - Library Management System (Phase 2)

Database: SQL Server (LibraryDB) - Data access: ADO.NET and Entity Framework Core

| ID | Feature | Steps / Input | Expected Result | Actual Result | Status |
|---|---|---|---|---|---|
| TC-01 | Start | Run the program while SQL Server is stopped | Message "Cannot connect to the database" and the program closes | Same as expected | Pass |
| TC-02 | Login | Leave username and password empty, press Login | Warning "Please enter username and password" | Same as expected | Pass |
| TC-03 | Login | Username: admin, Password: wrong | Error "Wrong username or password", password box is cleared | Same as expected | Pass |
| TC-04 | Login | Username: admin, Password: ADMIN123 (capital letters) | Error "Wrong username or password" (password is case-sensitive) | Same as expected | Pass |
| TC-05 | Login | Username: admin, Password: admin123, press Enter | Main form opens, books table opens inside it, status bar shows the numbers from the database | Same as expected | Pass |
| TC-06 | Search | Search by Author, type "orw" | Only "1984" and "Animal Farm" are shown while typing | Same as expected | Pass |
| TC-07 | Search | Search by Title, type "xyz" | Table is empty, "Books: 0" | Same as expected | Pass |
| TC-08 | Buttons | Open the books form without selecting a row | Edit and Delete buttons are disabled until a book is selected | Same as expected | Pass |
| TC-09 | Add - validation | Add New Book, leave Title empty, press Save | Warning "Please enter the book title" | Same as expected | Pass |
| TC-10 | Add - validation | Type letters in the ISBN box | Letters are not written (digits only) | Same as expected | Pass |
| TC-11 | Add - validation | ISBN: 12345 (5 digits) | Warning "ISBN must be 10 or 13 digits" | Same as expected | Pass |
| TC-12 | Add - validation | ISBN: 9780132350884 (already used by "Clean Code") | Warning "Another book already has this ISBN" | Same as expected | Pass |
| TC-13 | Add - validation | Do not select an author or a category | Warning "Please select an author" / "Please select a category" | Same as expected | Pass |
| TC-14 | Add | Title: Test Book, ISBN: 1234567890, Author, Category, Year 2020, Quantity 2, press Save | "Book added successfully", the book appears in the table, Books count +1 | Same as expected | Pass |
| TC-15 | Add - transaction | After TC-14, in SSMS run SELECT * FROM Books and SELECT * FROM ActivityLog | The book is in Books AND a row "Add / Test Book / admin" is in ActivityLog | Same as expected | Pass |
| TC-16 | Cancel | Add New Book, type something, press Esc (or Cancel) | Form closes, nothing is saved | Same as expected | Pass |
| TC-17 | Edit | Double-click "Test Book", change Quantity to 5, press Save | Form opens filled with "Edit Book" title, after Save the table shows Quantity 5 and ActivityLog has an "Edit" row | Same as expected | Pass |
| TC-18 | Delete | Select "Test Book", press Delete, choose No | Nothing is deleted | Same as expected | Pass |
| TC-19 | Delete - transaction | Select "Test Book", press Delete, choose Yes | Book is deleted from Books AND a "Delete" row is added to ActivityLog | Same as expected | Pass |
| TC-20 | Transaction rollback | In SSMS run: EXEC sp_rename 'ActivityLog', 'ActivityLog_tmp'; then delete a book in the program; then run: EXEC sp_rename 'ActivityLog_tmp', 'ActivityLog'; | Error message is shown and the book is NOT deleted (the transaction is rolled back because the log could not be written) | Same as expected | Pass |
| TC-21 | Persistence | Close the program and open it again | All added / edited / deleted changes are still there (saved in the database) | Same as expected | Pass |
| TC-22 | Reports | Reports > Statistics | Summary numbers, books per category, books per author, low stock books and activity log are shown | Same as expected | Pass |
| TC-23 | Logout | Account > Logout > Yes | Main form closes and the login form appears again | Same as expected | Pass |