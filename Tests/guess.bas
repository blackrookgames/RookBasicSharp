' This shows off how the interpreter can be customized with custom commands and functions

randomize
let correct = rnd(100)

prompt:
print "Enter a number"
input guess

if not isnum(guess) then
    print "Not a number"
    goto prompt
endif

if guess < correct then
    print "Higher"
    goto prompt
endif

if guess > correct then
    print "Lower"
    goto prompt
endif

print "Correct!!!"