
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180094d20 <.text+0x93d20>:
   180094d20:	48 89 6c 24 18       	mov    QWORD PTR [rsp+0x18],rbp
   180094d25:	57                   	push   rdi
   180094d26:	48 83 ec 40          	sub    rsp,0x40
   180094d2a:	e8 d1 00 66 00       	call   0x1806f4e00
   180094d2f:	48 8b f8             	mov    rdi,rax
   180094d32:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
   180094d39:	00 
   180094d3a:	48 8d 05 6f c2 aa 02 	lea    rax,[rip+0x2aac26f]        # 0x182b40fb0
   180094d41:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180094d46:	48 8d 05 6b be bc 03 	lea    rax,[rip+0x3bcbe6b]        # 0x183c60bb8
   180094d4d:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   180094d52:	48 63 2f             	movsxd rbp,DWORD PTR [rdi]
   180094d55:	3b 6f 10             	cmp    ebp,DWORD PTR [rdi+0x10]
   180094d58:	0f 85 be 00 00 00    	jne    0x180094e1c
   180094d5e:	f7 47 14 00 00 00 40 	test   DWORD PTR [rdi+0x14],0x40000000
   180094d65:	0f 85 b1 00 00 00    	jne    0x180094e1c
   180094d6b:	8b 4f 10             	mov    ecx,DWORD PTR [rdi+0x10]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180094d6e <.text+0x93d6e>:
   180094d6e:	48 89 5c 24 50       	mov    QWORD PTR [rsp+0x50],rbx

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180094d73 <.text+0x93d73>:
   180094d73:	48 89 74 24 58       	mov    QWORD PTR [rsp+0x58],rsi
   180094d78:	81 f9 fe ff ff 7f    	cmp    ecx,0x7ffffffe
   180094d7e:	7e 0b                	jle    0x180094d8b
   180094d80:	ba 01 00 00 00       	mov    edx,0x1
   180094d85:	ff 15 a5 e5 90 02    	call   QWORD PTR [rip+0x290e5a5]        # 0x1829a3330
   180094d8b:	8b 4f 10             	mov    ecx,DWORD PTR [rdi+0x10]
   180094d8e:	41 b9 18 00 00 00    	mov    r9d,0x18
   180094d94:	8b 57 14             	mov    edx,DWORD PTR [rdi+0x14]
   180094d97:	81 e2 ff ff ff 3f    	and    edx,0x3fffffff
   180094d9d:	8d 71 01             	lea    esi,[rcx+0x1]
   180094da0:	44 8b c6             	mov    r8d,esi
   180094da3:	ff 15 97 e5 90 02    	call   QWORD PTR [rip+0x290e597]        # 0x1829a3340
   180094da9:	8b d8                	mov    ebx,eax
   180094dab:	3b c6                	cmp    eax,esi
   180094dad:	7d 1f                	jge    0x180094dce
   180094daf:	85 c0                	test   eax,eax
   180094db1:	75 0d                	jne    0x180094dc0
   180094db3:	83 fe ff             	cmp    esi,0xffffffff
   180094db6:	7f 08                	jg     0x180094dc0
   180094db8:	bb ff ff ff ff       	mov    ebx,0xffffffff
   180094dbd:	eb 0f                	jmp    0x180094dce
   180094dbf:	90                   	nop
   180094dc0:	8d 04 33             	lea    eax,[rbx+rsi*1]
   180094dc3:	99                   	cdq
   180094dc4:	2b c2                	sub    eax,edx
   180094dc6:	d1 f8                	sar    eax,1
   180094dc8:	8b d8                	mov    ebx,eax
   180094dca:	3b c6                	cmp    eax,esi
   180094dcc:	7c f2                	jl     0x180094dc0
   180094dce:	48 63 47 10          	movsxd rax,DWORD PTR [rdi+0x10]
   180094dd2:	48 8b 4f 08          	mov    rcx,QWORD PTR [rdi+0x8]
   180094dd6:	4c 8d 0c 40          	lea    r9,[rax+rax*2]
   180094dda:	48 63 c3             	movsxd rax,ebx
   180094ddd:	49 c1 e1 03          	shl    r9,0x3
   180094de1:	f7 47 14 00 00 00 c0 	test   DWORD PTR [rdi+0x14],0xc0000000
   180094de8:	4c 8d 04 40          	lea    r8,[rax+rax*2]
   180094dec:	0f 94 c2             	sete   dl
   180094def:	49 c1 e0 03          	shl    r8,0x3
   180094df3:	ff 15 3f e5 90 02    	call   QWORD PTR [rip+0x290e53f]        # 0x1829a3338
   180094df9:	48 8b 74 24 58       	mov    rsi,QWORD PTR [rsp+0x58]
   180094dfe:	48 89 47 08          	mov    QWORD PTR [rdi+0x8],rax
   180094e02:	8b 47 14             	mov    eax,DWORD PTR [rdi+0x14]
   180094e05:	a9 00 00 00 c0       	test   eax,0xc0000000
   180094e0a:	74 08                	je     0x180094e14

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180094e0c <.text+0x93e0c>:
   180094e0c:	25 ff ff ff 3f       	and    eax,0x3fffffff
   180094e11:	89 47 14             	mov    DWORD PTR [rdi+0x14],eax
   180094e14:	89 5f 10             	mov    DWORD PTR [rdi+0x10],ebx
   180094e17:	48 8b 5c 24 50       	mov    rbx,QWORD PTR [rsp+0x50]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180094e1c <.text+0x93e1c>:
   180094e1c:	ff 07                	inc    DWORD PTR [rdi]
   180094e1e:	48 8d 0c 6d 00 00 00 	lea    rcx,[rbp*2+0x0]
   180094e25:	00 
   180094e26:	48 8b 47 08          	mov    rax,QWORD PTR [rdi+0x8]
   180094e2a:	48 03 cd             	add    rcx,rbp
   180094e2d:	0f 10 44 24 20       	movups xmm0,XMMWORD PTR [rsp+0x20]
   180094e32:	48 8b 6c 24 60       	mov    rbp,QWORD PTR [rsp+0x60]
   180094e37:	f2 0f 10 4c 24 30    	movsd  xmm1,QWORD PTR [rsp+0x30]
   180094e3d:	0f 11 04 c8          	movups XMMWORD PTR [rax+rcx*8],xmm0
   180094e41:	f2 0f 11 4c c8 10    	movsd  QWORD PTR [rax+rcx*8+0x10],xmm1
   180094e47:	48 83 c4 40          	add    rsp,0x40
   180094e4b:	5f                   	pop    rdi
   180094e4c:	c3                   	ret
