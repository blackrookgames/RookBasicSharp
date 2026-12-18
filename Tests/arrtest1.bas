' Declare string
strr = "Test"

' BASIC-style indexing
print strr(0);
print strr(1);
' C-style indexing
print strr[2];
print strr[3]

' Declare array
dim arr1a[3]

' Assign array reference to another variable
arr1b = arr1a

' Set array values
arr1b[0] = 7
arr1b[1] = 8
arr1b[2] = 9

' BASIC-style indexing
print arr1a(0)
print arr1a(1)
print arr1a(2)
' C-style indexing
print arr1b[0]
print arr1b[1]
print arr1b[2]