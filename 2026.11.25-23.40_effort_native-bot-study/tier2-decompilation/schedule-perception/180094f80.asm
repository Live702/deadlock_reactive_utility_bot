
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180094f80 <.text+0x93f80>:
   180094f80:	48 89 6c 24 18       	mov    QWORD PTR [rsp+0x18],rbp
   180094f85:	57                   	push   rdi
   180094f86:	48 83 ec 40          	sub    rsp,0x40
   180094f8a:	e8 71 fe 65 00       	call   0x1806f4e00
   180094f8f:	48 8b f8             	mov    rdi,rax
   180094f92:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
   180094f99:	00 
   180094f9a:	48 8d 05 df be aa 02 	lea    rax,[rip+0x2aabedf]        # 0x182b40e80
   180094fa1:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180094fa6:	48 8d 05 8b ba bc 03 	lea    rax,[rip+0x3bcba8b]        # 0x183c60a38
   180094fad:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   180094fb2:	48 63 2f             	movsxd rbp,DWORD PTR [rdi]
   180094fb5:	3b 6f 10             	cmp    ebp,DWORD PTR [rdi+0x10]
   180094fb8:	0f 85 be 00 00 00    	jne    0x18009507c
   180094fbe:	f7 47 14 00 00 00 40 	test   DWORD PTR [rdi+0x14],0x40000000
   180094fc5:	0f 85 b1 00 00 00    	jne    0x18009507c
   180094fcb:	8b 4f 10             	mov    ecx,DWORD PTR [rdi+0x10]
