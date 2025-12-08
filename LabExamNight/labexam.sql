-- For each project, list the project name and the total hours per week (by all employees) spent on that project. 
SELECT Pname , SUM(Hours) FROM PROJECT, WORKS_ON WHERE Pnumber = Pno GROUP BY Pname

-- Retrieve the names of employees who work on every project.
SELECT Fname, Lname
FROM EMPLOYEE E
WHERE NOT EXISTS (
    SELECT *
    FROM PROJECT P
    WHERE NOT EXISTS (
        SELECT *
        FROM WORKS_ON W
        WHERE W.Essn = E.Ssn
          AND W.Pno = P.Pnumber
    )
);

SELECT E.Fname, E.Lname
FROM EMPLOYEE E
WHERE NOT EXISTS (
    SELECT *
    FROM PROJECT P
    WHERE P.Plocation = 'Stafford'
    AND NOT EXISTS (
        SELECT *
        FROM WORKS_ON W
        WHERE W.Essn = E.Ssn
        AND W.Pno = P.Pnumber
    )
);

-- Retrieve the names of employees who do not work on any project.
SELECT Fname, Lname
FROM EMPLOYEE E
WHERE NOT EXISTS (
    SELECT *
    FROM WORKS_ON W
    WHERE W.Essn = E.Ssn
);

-- For each department, retrieve the department name, and the average salary of employees working in that department.
SELECT Dname, AVG(Salary) FROM DEPARTMENT D, EMPLOYEE E WHERE D.Dnumebr = E.Dno GROUP BY D.Dname

-- Retrieve the average salary of all female employees
SELECT AVG(Salary) FROM EMPLOYEE WHERE Sex = 'F'

-- Find the names and addresses of employees who work on at least one project located in Houston but whose department has no location in Houston.
SELECT Fname, Minit, Lname, Address FROM EMPLOYEE E,DEPARTMENT D,PROJECT P, WORKS_ON W, DEPARTMENT_LOCATION DL WHERE W.Essn = E.Ssn AND W.Pno = P.Pnumber AND P.Plocation LIKE '%Houston%' AND E.Dno = D.Dnumber AND DL.Dnumber = D.Dnumber AND DL.Dlocation NOT IN ('%Houston%')

SELECT DISTINCT E.Fname, E.Minit, E.Lname, E.Address
FROM EMPLOYEE E
JOIN WORKS_ON W ON E.Ssn = W.Essn
JOIN PROJECT P ON W.Pno = P.Pnumber
WHERE P.Plocation = 'Houston'
AND E.Dno NOT IN (
    SELECT DL.Dnumber
    FROM DEPARTMENT_LOCATION DL
    WHERE DL.Dlocation = 'Houston'
);

-- List the last names of department managers who have no dependents.
SELECT Lname 
FROM EMPLOYEE E, DEPARTMENT DE 
WHERE DE.Mgr_ssn = E.Ssn AND NOT EXISTS(
    SELECT *
    FROM DEPENDENT D
    WHERE D.Essn = E.Ssn
)

-- For each department whose average employee salary is more than $30000, retrieve the department name and the number of employees working for that department. 
SELECT Dname, COUNT(*) FROM DEPARTMENT D JOIN EMPLOYEE E ON D.Dnumber = E.Dno GROUP BY Dname HAVING AVG(E.Salary) > 30000

-- Suppose we want the number of male employees in each department rather than all employees .Can we specify this query in SQL? Why or why not? 
SELECT Dname, COUNT(*) FROM DEPARTMENT D JOIN EMPLOYEE E ON D.Dnumber = E.Dno AND E.Sex='M'GROUP BY Dname HAVING AVG(E.Salary) > 30000 -- NOT CORRECT

SELECT 
    D.Dname,
    COUNT(CASE WHEN E.Sex = 'M' THEN 1 END) AS Male_Count,
    AVG(E.Salary) AS Avg_Salary_All
FROM DEPARTMENT D
JOIN EMPLOYEE E ON D.Dnumber = E.Dno
GROUP BY D.Dname
HAVING AVG(E.Salary) > 30000;

--  Retrieve the names and major departments of all straight-A students (students who have a grade of A in all their courses).
SELECT S.Sname, S.MajorDept
FROM STUDENT S
JOIN ENROLL E ON S.SID = E.SID
GROUP BY S.SID, S.Sname, S.MajorDept
HAVING MIN(E.Grade) = 'A';

SELECT S.Sname, S.MajorDept
FROM STUDENT S
WHERE NOT EXISTS (
    SELECT *
    FROM ENROLL E
    WHERE E.SID = S.SID
      AND E.Grade <> 'A' -- not equal
);

-- Retrieve the names and major departments of all students who do not have a grade of A in any of their courses.
SELECT S.Sname, S.MajorDept
FROM STUDENT S
WHERE NOT EXISTS (
    SELECT *
    FROM ENROLL E
    WHERE E.SID = S.SID
      AND E.Grade = 'A'
);

-- Retrieve the names of all employees who work in the department that has the employee with the highest salary among all employees. 
SELECT E.Fname, E.Lname
FROM EMPLOYEE E
WHERE E.Dno = ( -- Take care of is it = or IN 
    SELECT Dno
    FROM EMPLOYEE
    WHERE Salary = (SELECT MAX(Salary) FROM EMPLOYEE)
);

-- Retrieve the names of all employees whose supervisor’s supervisor has ‘888665555’ for Ssn. 
SELECT E.Fname, E.Lname 
FROM EMPLOYEE E
WHERE E.Super_Ssn IN (
    SELECT P.Ssn
    FROM EMPLOYEE P
    WHERE P.Super_Ssn = '888665555'
)

-- Retrieve the names of employees who make at least $10,000 more than the employee who is paid the least in the company. 
SELECT E.Fname, E.Lname
FROM EMPLOYEE E
WHERE E.Salary >= (SELECT MIN(Salary) + 10000 FROM EMPLOYEE)

-- For each employee, retrieve their name and the total number of projects they work on.
SELECT E.Fname, E.Lname, COUNT(W.Pno) AS ProjectCount
FROM EMPLOYEE E
LEFT JOIN WORKS_ON W ON E.Ssn = W.Essn -- Use LEFT JOIN 
GROUP BY E.Ssn, E.Fname, E.Lname;

-- Find the total number of dependents for each employee who has at least one dependent.
SELECT E.Fname, E.Lname, COUNT(*) AS DependentCount
FROM EMPLOYEE E
JOIN DEPENDENT D ON E.Ssn = D.Essn --INNER JOIN excludes employees without dependents.
GROUP BY E.Ssn, E.Fname, E.Lname;

-- Find projects that have more than 3 employees working on them and total more than 40 hours per week.
SELECT P.Pname, COUNT(*) AS EmployeeCount, SUM(W.Hours) AS TotalHours
FROM PROJECT P
JOIN WORKS_ON W ON P.Pnumber = W.Pno
GROUP BY P.Pnumber, P.Pname
HAVING COUNT(*) > 3 AND SUM(W.Hours) > 40;

-- Retrieve the names of employees who have dependents but don't manage any department.
SELECT E.Fname, E.Lname
FROM EMPLOYEE E
WHERE EXISTS (
    SELECT *
    FROM DEPENDENT D
    WHERE D.Essn = E.Ssn
)
AND NOT EXISTS (
    SELECT *
    FROM DEPARTMENT Dept
    WHERE Dept.Mgr_ssn = E.Ssn
);


