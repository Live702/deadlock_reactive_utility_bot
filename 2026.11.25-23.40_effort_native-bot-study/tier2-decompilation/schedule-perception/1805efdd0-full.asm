
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805efdd0 <.text+0x5eedd0>:
   1805efdd0:	48 8b 91 40 0d 00 00 	mov    rdx,QWORD PTR [rcx+0xd40]
   1805efdd7:	33 c9                	xor    ecx,ecx
   1805efdd9:	48 85 d2             	test   rdx,rdx
   1805efddc:	74 54                	je     0x1805efe32
   1805efdde:	8b 52 48             	mov    edx,DWORD PTR [rdx+0x48]
   1805efde1:	83 fa ff             	cmp    edx,0xffffffff
   1805efde4:	74 4c                	je     0x1805efe32
   1805efde6:	4c 8b 05 63 c1 3d 03 	mov    r8,QWORD PTR [rip+0x33dc163]        # 0x1839cbf50
   1805efded:	4d 85 c0             	test   r8,r8
   1805efdf0:	74 40                	je     0x1805efe32
   1805efdf2:	83 fa fe             	cmp    edx,0xfffffffe
   1805efdf5:	74 30                	je     0x1805efe27
   1805efdf7:	8b c2                	mov    eax,edx
   1805efdf9:	25 ff 7f 00 00       	and    eax,0x7fff
   1805efdfe:	44 8b c8             	mov    r9d,eax
   1805efe01:	48 c1 e8 09          	shr    rax,0x9
   1805efe05:	4d 8b 14 c0          	mov    r10,QWORD PTR [r8+rax*8]
   1805efe09:	4d 85 d2             	test   r10,r10
   1805efe0c:	74 19                	je     0x1805efe27
   1805efe0e:	41 81 e1 ff 01 00 00 	and    r9d,0x1ff
   1805efe15:	49 6b c1 70          	imul   rax,r9,0x70
   1805efe19:	49 03 c2             	add    rax,r10
   1805efe1c:	74 09                	je     0x1805efe27
   1805efe1e:	39 50 10             	cmp    DWORD PTR [rax+0x10],edx
   1805efe21:	48 0f 45 c1          	cmovne rax,rcx
   1805efe25:	eb 03                	jmp    0x1805efe2a
   1805efe27:	48 8b c1             	mov    rax,rcx
   1805efe2a:	48 85 c0             	test   rax,rax
   1805efe2d:	74 03                	je     0x1805efe32
   1805efe2f:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1805efe32:	48 8b c1             	mov    rax,rcx
   1805efe35:	c3                   	ret
   1805efe36:	cc                   	int3
   1805efe37:	cc                   	int3
   1805efe38:	cc                   	int3
   1805efe39:	cc                   	int3
   1805efe3a:	cc                   	int3
   1805efe3b:	cc                   	int3
   1805efe3c:	cc                   	int3
   1805efe3d:	cc                   	int3
   1805efe3e:	cc                   	int3
   1805efe3f:	cc                   	int3
   1805efe40:	48 8b 41 38          	mov    rax,QWORD PTR [rcx+0x38]
   1805efe44:	8b                   	.byte 0x8b
   1805efe45:	80                   	.byte 0x80
   1805efe46:	90                   	nop
   1805efe47:	03                   	.byte 0x3
