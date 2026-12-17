gosub subroutine
print a
goto not_end

subroutine:
let a = 3
return

the_end:
print "The end"
end

not_end:
goto the_end