
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180096600 <.text+0x95600>:
   180096600:	48 8b c4             	mov    rax,rsp
   180096603:	53                   	push   rbx
   180096604:	48 81 ec b0 00 00 00 	sub    rsp,0xb0
   18009660b:	33 db                	xor    ebx,ebx
   18009660d:	48 8d 0d 64 c2 bc 03 	lea    rcx,[rip+0x3bcc264]        # 0x183c62878
   180096614:	89 5c 24 30          	mov    DWORD PTR [rsp+0x30],ebx
   180096618:	0f 57 c0             	xorps  xmm0,xmm0
   18009661b:	66 89 5c 24 35       	mov    WORD PTR [rsp+0x35],bx
   180096620:	0f 57 c9             	xorps  xmm1,xmm1
   180096623:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   180096628:	41 b8 05 00 00 00    	mov    r8d,0x5
   18009662e:	48 89 58 b0          	mov    QWORD PTR [rax-0x50],rbx
   180096632:	ba ff ff ff ff       	mov    edx,0xffffffff
   180096637:	48 89 58 b8          	mov    QWORD PTR [rax-0x48],rbx
   18009663b:	0f 11 48 8f          	movups XMMWORD PTR [rax-0x71],xmm1
   18009663f:	48 89 58 c0          	mov    QWORD PTR [rax-0x40],rbx
   180096643:	0f 11 40 9f          	movups XMMWORD PTR [rax-0x61],xmm0
   180096647:	48 89 58 c8          	mov    QWORD PTR [rax-0x38],rbx
   18009664b:	48 89 58 d0          	mov    QWORD PTR [rax-0x30],rbx
   18009664f:	88 58 e8             	mov    BYTE PTR [rax-0x18],bl
   180096652:	48 89 58 e0          	mov    QWORD PTR [rax-0x20],rbx
   180096656:	66 44 89 40 d8       	mov    WORD PTR [rax-0x28],r8w
   18009665b:	e8 50 cd 7f 02       	call   0x1828933b0
   180096660:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   180096665:	c6 44 24 34 01       	mov    BYTE PTR [rsp+0x34],0x1
   18009666a:	4c 8d 0d 35 a9 92 02 	lea    r9,[rip+0x292a935]        # 0x1829c0fa6
   180096671:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180096676:	41 b8 00 20 08 00    	mov    r8d,0x82000
   18009667c:	89 5c 24 37          	mov    DWORD PTR [rsp+0x37],ebx
   180096680:	48 8d 15 e1 c6 aa 02 	lea    rdx,[rip+0x2aac6e1]        # 0x182b42d68
   180096687:	48 8d 0d ea c1 bc 03 	lea    rcx,[rip+0x3bcc1ea]        # 0x183c62878
   18009668e:	e8 4d da 7f 02       	call   0x1828940e0
   180096693:	48 8d 0d 06 e7 89 02 	lea    rcx,[rip+0x289e706]        # 0x182934da0
   18009669a:	48 81 c4 b0 00 00 00 	add    rsp,0xb0
   1800966a1:	5b                   	pop    rbx
   1800966a2:	e9 11 70 83 02       	jmp    0x1828cd6b8
