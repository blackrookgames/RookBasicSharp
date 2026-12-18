let strr = "This is a test"
for n = 0 to len(strr) - 1
    print strr(n);
next
print

dim fruits()
push fruits, "Apple"
push fruits, "Banana"
push fruits, "Date"
insert fruits, 2, "Cherry"
print len(fruits);" fruits:"
for n = len(fruits) - 1 to 0 step -1
    print "  ";fruits(n)
next

PRINT "Removing ";POP(fruits)
PRINT "Removing ";POP(fruits)
PRINT "Removing ";POP(fruits)
PRINT "Removing ";POP(fruits)

dim arr4x3(4,3)
print "4x3 array is ";len(arr4x3, 0);" by ";len(arr4x3, 1);" units"