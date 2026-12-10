
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180096760 <.text+0x95760>:
   180096760:	4c 8b dc             	mov    r11,rsp
   180096763:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   18009676a:	33 c0                	xor    eax,eax
   18009676c:	48 8d 0d 25 c0 bc 03 	lea    rcx,[rip+0x3bcc025]        # 0x183c62798
   180096773:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   180096777:	0f 57 c0             	xorps  xmm0,xmm0
   18009677a:	66 89 44 24 35       	mov    WORD PTR [rsp+0x35],ax
   18009677f:	0f 57 c9             	xorps  xmm1,xmm1
   180096782:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   180096787:	ba ff ff ff ff       	mov    edx,0xffffffff
   18009678c:	45 33 c0             	xor    r8d,r8d
   18009678f:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   180096794:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   180096799:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   18009679d:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   1800967a1:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   1800967a5:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   1800967a9:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   1800967ad:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   1800967b1:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   1800967b5:	66 41 89 43 d8       	mov    WORD PTR [r11-0x28],ax
   1800967ba:	e8 f1 cb 7f 02       	call   0x1828933b0
   1800967bf:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   1800967c4:	c6 44 24 34 01       	mov    BYTE PTR [rsp+0x34],0x1
   1800967c9:	4c 8d 0d 48 c1 aa 02 	lea    r9,[rip+0x2aac148]        # 0x182b42918
   1800967d0:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   1800967d5:	41 b8 02 00 08 00    	mov    r8d,0x80002
   1800967db:	c6 44 24 37 00       	mov    BYTE PTR [rsp+0x37],0x0
   1800967e0:	48 8d 15 51 c1 aa 02 	lea    rdx,[rip+0x2aac151]        # 0x182b42938
   1800967e7:	48 8d 0d aa bf bc 03 	lea    rcx,[rip+0x3bcbfaa]        # 0x183c62798
   1800967ee:	e8 ed d8 7f 02       	call   0x1828940e0
   1800967f3:	48 8d 0d e6 e5 89 02 	lea    rcx,[rip+0x289e5e6]        # 0x182934de0
   1800967fa:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   180096801:	e9 b2 6e 83 02       	jmp    0x1828cd6b8
