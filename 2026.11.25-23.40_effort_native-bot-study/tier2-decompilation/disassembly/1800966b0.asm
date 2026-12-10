
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001800966b0 <.text+0x956b0>:
   1800966b0:	4c 8b dc             	mov    r11,rsp
   1800966b3:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   1800966ba:	33 c0                	xor    eax,eax
   1800966bc:	48 8d 0d c5 c1 bc 03 	lea    rcx,[rip+0x3bcc1c5]        # 0x183c62888
   1800966c3:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   1800966c7:	0f 57 c0             	xorps  xmm0,xmm0
   1800966ca:	66 89 44 24 35       	mov    WORD PTR [rsp+0x35],ax
   1800966cf:	0f 57 c9             	xorps  xmm1,xmm1
   1800966d2:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   1800966d7:	ba ff ff ff ff       	mov    edx,0xffffffff
   1800966dc:	45 33 c0             	xor    r8d,r8d
   1800966df:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   1800966e4:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   1800966e9:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   1800966ed:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   1800966f1:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   1800966f5:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   1800966f9:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   1800966fd:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   180096701:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   180096705:	66 41 89 43 d8       	mov    WORD PTR [r11-0x28],ax
   18009670a:	e8 a1 cc 7f 02       	call   0x1828933b0
   18009670f:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   180096714:	c6 44 24 34 01       	mov    BYTE PTR [rsp+0x34],0x1
   180096719:	4c 8d 0d 86 a8 92 02 	lea    r9,[rip+0x292a886]        # 0x1829c0fa6
   180096720:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180096725:	41 b8 00 20 08 00    	mov    r8d,0x82000
   18009672b:	c6 44 24 37 00       	mov    BYTE PTR [rsp+0x37],0x0
   180096730:	48 8d 15 59 c6 aa 02 	lea    rdx,[rip+0x2aac659]        # 0x182b42d90
   180096737:	48 8d 0d 4a c1 bc 03 	lea    rcx,[rip+0x3bcc14a]        # 0x183c62888
   18009673e:	e8 9d d9 7f 02       	call   0x1828940e0
   180096743:	48 8d 0d 76 e6 89 02 	lea    rcx,[rip+0x289e676]        # 0x182934dc0
   18009674a:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   180096751:	e9 62 6f 83 02       	jmp    0x1828cd6b8
