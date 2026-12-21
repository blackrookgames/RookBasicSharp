def fibonacci count
    local fib0, fib1, sum, i
    ' Print header
    print "First ";count;" number";
    if count != 1 then : print "s"; : endif
    print ":"
    ' Compute numbers
    if count >= 2 then
        print "0 1";
        fib0 = 0
        fib1 = 1
        for i = 2 to count - 1
            sum = fib0 + fib1
            print " ";sum;
            fib0 = fib1
            fib1 = sum
        next
        print
    elseif count > 0 then
        print "0"
    else
        return
    endif
enddef

fibonacci -1
print

fibonacci 0
print

fibonacci 1
print

fibonacci 2
print

fibonacci 5
print

fibonacci 10
print

fibonacci 15
print

fibonacci 20
print