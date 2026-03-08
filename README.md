EU-Data-Analysis
=================

Small console app to analyze EU GDP growth and inflation data from a CSV file.

How to run
----------
1. Open the solution in Visual Studio 2022/2026.
2. Make sure `eu_economic_data.csv` is present in the project root or adjust the path in `Program.cs`.
3. Ensure a MySQL server is running if you want to use the database insert feature (see `DatabaseService.cs`).
4. Build and run the project.

Notes
-----
- The CSV uses `;` as separator and expects values like `1,8%` or `1.7%`. The reader will handle both `,` and `.` decimal separators and strips the `%` sign.
- Output uses UTF-8 encoding for box-drawing characters; if characters render incorrectly, set console font to a Unicode font (Consolas) or run `chcp 65001`.

License
-------
This project is for demonstration / educational purposes.
