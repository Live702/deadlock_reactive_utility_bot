
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180096550 <.text+0x95550>:
   180096550:	4c 8b dc             	mov    r11,rsp
   180096553:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   18009655a:	33 c0                	xor    eax,eax
   18009655c:	48 8d 0d 05 c3 bc 03 	lea    rcx,[rip+0x3bcc305]        # 0x183c62868
   180096563:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   180096567:	0f 57 c0             	xorps  xmm0,xmm0
   18009656a:	66 89 44 24 35       	mov    WORD PTR [rsp+0x35],ax
   18009656f:	0f 57 c9             	xorps  xmm1,xmm1
   180096572:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   180096577:	ba ff ff ff ff       	mov    edx,0xffffffff
   18009657c:	45 33 c0             	xor    r8d,r8d
   18009657f:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   180096584:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   180096589:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   18009658d:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   180096591:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   180096595:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   180096599:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   18009659d:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   1800965a1:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   1800965a5:	66 41 89 43 d8       	mov    WORD PTR [r11-0x28],ax
   1800965aa:	e8 01 ce 7f 02       	call   0x1828933b0
   1800965af:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   1800965b4:	c6 44 24 34 01       	mov    BYTE PTR [rsp+0x34],0x1
   1800965b9:	4c 8d 0d e6 a9 92 02 	lea    r9,[rip+0x292a9e6]        # 0x1829c0fa6
   1800965c0:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   1800965c5:	41 b8 00 20 08 00    	mov    r8d,0x82000
   1800965cb:	c6 44 24 37 00       	mov    BYTE PTR [rsp+0x37],0x0
   1800965d0:	48 8d 15 69 c7 aa 02 	lea    rdx,[rip+0x2aac769]        # 0x182b42d40
   1800965d7:	48 8d 0d 8a c2 bc 03 	lea    rcx,[rip+0x3bcc28a]        # 0x183c62868
   1800965de:	e8 fd da 7f 02       	call   0x1828940e0
   1800965e3:	48 8d 0d 96 e7 89 02 	lea    rcx,[rip+0x289e796]        # 0x182934d80
   1800965ea:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   1800965f1:	e9 c2 70 83 02       	jmp    0x1828cd6b8
