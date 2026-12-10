
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001800968b0 <.text+0x958b0>:
   1800968b0:	4c 8b dc             	mov    r11,rsp
   1800968b3:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   1800968ba:	33 c0                	xor    eax,eax
   1800968bc:	48 8d 0d 6d bc bc 03 	lea    rcx,[rip+0x3bcbc6d]        # 0x183c62530
   1800968c3:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   1800968c7:	0f 57 c0             	xorps  xmm0,xmm0
   1800968ca:	66 89 44 24 35       	mov    WORD PTR [rsp+0x35],ax
   1800968cf:	0f 57 c9             	xorps  xmm1,xmm1
   1800968d2:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   1800968d7:	41 b8 05 00 00 00    	mov    r8d,0x5
   1800968dd:	ba ff ff ff ff       	mov    edx,0xffffffff
   1800968e2:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   1800968e7:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   1800968ec:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   1800968f0:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   1800968f4:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   1800968f8:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   1800968fc:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   180096900:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   180096904:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   180096908:	66 45 89 43 d8       	mov    WORD PTR [r11-0x28],r8w
   18009690d:	e8 9e ca 7f 02       	call   0x1828933b0
   180096912:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   180096917:	c6 44 24 34 01       	mov    BYTE PTR [rsp+0x34],0x1
   18009691c:	4c 8d 0d 1d ce aa 02 	lea    r9,[rip+0x2aace1d]        # 0x182b43740
   180096923:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180096928:	41 b8 02 00 00 00    	mov    r8d,0x2
   18009692e:	c7 44 24 37 ff ff ff 	mov    DWORD PTR [rsp+0x37],0xffffffff
   180096935:	ff 
   180096936:	48 8d 15 23 ce aa 02 	lea    rdx,[rip+0x2aace23]        # 0x182b43760
   18009693d:	48 8d 0d ec bb bc 03 	lea    rcx,[rip+0x3bcbbec]        # 0x183c62530
   180096944:	e8 97 d7 7f 02       	call   0x1828940e0
   180096949:	48 8d 0d d0 e4 89 02 	lea    rcx,[rip+0x289e4d0]        # 0x182934e20
   180096950:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   180096957:	e9 5c 6d 83 02       	jmp    0x1828cd6b8
