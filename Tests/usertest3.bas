def listargs * out *
    for i = 0 to argc() - 1
        print "arg";i;": ";argv(i)
    next
    for i = 0 to outc() - 1
        outv i,10+i
    next
enddef

listargs 1, 2, 3, 4 out s1, s2, s3

print "s1: ";s1
print "s2: ";s2
print "s3: ";s3