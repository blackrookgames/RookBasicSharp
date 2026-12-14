let i0 = 0

test_loop:
print "Index" + str(i0);
let i0 = i0 + 1
if i0 < 0x10 then
    goto test_loop
endif