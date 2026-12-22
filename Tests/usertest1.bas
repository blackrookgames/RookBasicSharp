str0 = "String0"
str1 = "String1"
str2 = concat(str0, str1)
print str2

dim te(1,2)

def testcmd arg
    print arg;arg
enddef

testcmd str0
testcmd str1
testcmd str2

def test1()
    def test2()
        def test3a()
        enddef
        def test3b()
        enddef
    enddef
enddef

def concat(s0,s1)
    if 1 then
    endif
    local ss
    ss = s0 + s1
    return ss
enddef