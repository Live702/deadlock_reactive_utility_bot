
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180c45b60 <.text+0xc44b60>:
   180c45b60:	48 81 ec c8 00 00 00 	sub    rsp,0xc8
   180c45b67:	48 8b 05 6a 8f 10 03 	mov    rax,QWORD PTR [rip+0x3108f6a]        # 0x183d4ead8
   180c45b6e:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   180c45b72:	0f 84 d5 00 00 00    	je     0x180c45c4d
   180c45b78:	80 3d 95 f5 10 03 00 	cmp    BYTE PTR [rip+0x310f595],0x0        # 0x183d55114
   180c45b7f:	75 0d                	jne    0x180c45b8e
   180c45b81:	48 8b 05 90 8f 10 03 	mov    rax,QWORD PTR [rip+0x3108f90]        # 0x183d4eb18
   180c45b88:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   180c45b8c:	74 0e                	je     0x180c45b9c
   180c45b8e:	c6 05 47 f5 10 03 01 	mov    BYTE PTR [rip+0x310f547],0x1        # 0x183d550dc
   180c45b95:	c6 05 78 f5 10 03 00 	mov    BYTE PTR [rip+0x310f578],0x0        # 0x183d55114
   180c45b9c:	8b 84 24 f8 00 00 00 	mov    eax,DWORD PTR [rsp+0xf8]
   180c45ba3:	0f 57 c0             	xorps  xmm0,xmm0
   180c45ba6:	89 44 24 54          	mov    DWORD PTR [rsp+0x54],eax
   180c45baa:	8b 84 24 00 01 00 00 	mov    eax,DWORD PTR [rsp+0x100]
   180c45bb1:	89 44 24 58          	mov    DWORD PTR [rsp+0x58],eax
   180c45bb5:	8b 84 24 08 01 00 00 	mov    eax,DWORD PTR [rsp+0x108]
   180c45bbc:	89 44 24 5c          	mov    DWORD PTR [rsp+0x5c],eax
   180c45bc0:	8b 84 24 18 01 00 00 	mov    eax,DWORD PTR [rsp+0x118]
   180c45bc7:	f3 0f 7f 44 24 68    	movdqu XMMWORD PTR [rsp+0x68],xmm0
   180c45bcd:	89 4c 24 50          	mov    DWORD PTR [rsp+0x50],ecx
   180c45bd1:	0f 10 44 24 50       	movups xmm0,XMMWORD PTR [rsp+0x50]
   180c45bd6:	48 8b 0d f3 75 10 03 	mov    rcx,QWORD PTR [rip+0x31075f3]        # 0x183d4d1d0
   180c45bdd:	4c 89 4c 24 60       	mov    QWORD PTR [rsp+0x60],r9
   180c45be2:	4c 8d 8c 24 88 00 00 	lea    r9,[rsp+0x88]
   180c45be9:	00 
   180c45bea:	0f 10 4c 24 60       	movups xmm1,XMMWORD PTR [rsp+0x60]
   180c45bef:	89 44 24 28          	mov    DWORD PTR [rsp+0x28],eax
   180c45bf3:	48 8b 84 24 f0 00 00 	mov    rax,QWORD PTR [rsp+0xf0]
   180c45bfa:	00 
   180c45bfb:	0f 11 84 24 88 00 00 	movups XMMWORD PTR [rsp+0x88],xmm0
   180c45c02:	00 
   180c45c03:	c6 44 24 78 00       	mov    BYTE PTR [rsp+0x78],0x0
   180c45c08:	0f 10 44 24 70       	movups xmm0,XMMWORD PTR [rsp+0x70]
   180c45c0d:	48 c7 84 24 80 00 00 	mov    QWORD PTR [rsp+0x80],0x0
   180c45c14:	00 00 00 00 00 
   180c45c19:	0f 11 8c 24 98 00 00 	movups XMMWORD PTR [rsp+0x98],xmm1
   180c45c20:	00 
   180c45c21:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180c45c26:	f2 0f 10 8c 24 80 00 	movsd  xmm1,QWORD PTR [rsp+0x80]
   180c45c2d:	00 00 
   180c45c2f:	0f 11 84 24 a8 00 00 	movups XMMWORD PTR [rsp+0xa8],xmm0
   180c45c36:	00 
   180c45c37:	f2 0f 11 8c 24 b8 00 	movsd  QWORD PTR [rsp+0xb8],xmm1
   180c45c3e:	00 00 
   180c45c40:	e8 cb 29 fd ff       	call   0x180c18610
   180c45c45:	48 81 c4 c8 00 00 00 	add    rsp,0xc8
   180c45c4c:	c3                   	ret
   180c45c4d:	48 81 c4 c8 00 00 00 	add    rsp,0xc8
   180c45c54:	e9 f7 01 00 00       	jmp    0x180c45e50
