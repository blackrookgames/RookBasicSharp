const #CONST0 = 11
const #CONST1 = #CONST0 * 2
const #CONST2 = 234

def inner
    const #CONST0 = 15
    const #CONST1 = #CONST0 * 4
    print "inner CONST0 = ";#CONST0
    print "inner CONST1 = ";#CONST1
    print "inner CONST2 = ";#CONST2 'CONST2 is only defined in outer scope
enddef

print "TRUE = ";#TRUE
print "FALSE = ";#FALSE
print "PI = ";#PI

print "CONST0 = ";#CONST0
print "CONST1 = ";#CONST1
print "CONST2 = ";#CONST2

inner

print "CONST0 = ";#CONST0
print "CONST1 = ";#CONST1
print "CONST2 = ";#CONST2