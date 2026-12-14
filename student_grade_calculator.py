# Student Grade Calculator
# A simple Python console application to calculate student grades.

def read_marks(subject):
    while True:
        try:
            marks = float(input(f"Enter marks in {subject} (0-100): "))
            if 0 <= marks <= 100:
                return marks
            print("Please enter marks between 0 and 100.")
        except ValueError:
            print("Please enter a valid number.")

def calculate_grade(average):
    if average >= 90:
        return "A+"
    elif average >= 80:
        return "A"
    elif average >= 70:
        return "B"
    elif average >= 60:
        return "C"
    elif average >= 50:
        return "D"
    elif average >= 35:
        return "E"
    return "F"

def main():
    print("=== Student Grade Calculator ===")
    name = input("Enter student name: ").strip() or "Student"

    subjects = ["Mathematics", "Physics", "Chemistry", "English", "Computer Science"]
    marks = {subject: read_marks(subject) for subject in subjects}

    total = sum(marks.values())
    average = total / len(subjects)
    grade = calculate_grade(average)

    print("\n=== Result ===")
    print(f"Student: {name}")
    for subject, score in marks.items():
        print(f"{subject}: {score:g}/100")
    print(f"Total: {total:g}/{len(subjects) * 100}")
    print(f"Average: {average:.2f}%")
    print(f"Grade: {grade}")

    failed = [subject for subject, score in marks.items() if score < 35]
    if failed:
        print("Status: Needs improvement")
        print("Subjects below 35:", ", ".join(failed))
    else:
        print("Status: Passed")

if __name__ == "__main__":
    main()
