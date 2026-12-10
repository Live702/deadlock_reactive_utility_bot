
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
