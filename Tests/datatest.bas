restore grades
read count
dim class_grades(count,2)
for i = 0 to count - 1
    read class_grades(i,0), class_grades(i,1)
next
print "Grades:"
for i = 0 to count - 1
    print class_grades(i,0), class_grades(i,1)
next
end

grades:
data 4
data "Pam", 34
data "Joe", 81
data "Sam", 100
data "Sarah", 75