import sys
from collections import Counter

def read_numbers(path):
    with open(path) as f:
        return [int(line) for line in f if line.strip()]

def main():
    path = sys.argv[1] if len(sys.argv) > 1 else "../puzzle-input.txt"
    numbers = read_numbers(path)
    for num, count in Counter(numbers).most_common(3):
        print(f"{num}: {count}")

if __name__ == "__main__":
    main()