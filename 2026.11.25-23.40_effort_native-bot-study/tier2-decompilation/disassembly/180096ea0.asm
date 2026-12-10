
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180096ea0 <.text+0x95ea0>:
   180096ea0:	4c 8b dc             	mov    r11,rsp
   180096ea3:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   180096eaa:	f3 0f 10 15 7e 04 94 	movss  xmm2,DWORD PTR [rip+0x294047e]        # 0x1829d7330
   180096eb1:	02 
   180096eb2:	48 8d 15 87 bc aa 02 	lea    rdx,[rip+0x2aabc87]        # 0x182b42b40
   180096eb9:	33 c0                	xor    eax,eax
   180096ebb:	48 8d 0d 26 b9 bc 03 	lea    rcx,[rip+0x3bcb926]        # 0x183c627e8
   180096ec2:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   180096ec6:	0f 57 c0             	xorps  xmm0,xmm0
   180096ec9:	66 89 44 24 34       	mov    WORD PTR [rsp+0x34],ax
   180096ece:	0f 57 c9             	xorps  xmm1,xmm1
   180096ed1:	88 44 24 36          	mov    BYTE PTR [rsp+0x36],al
   180096ed5:	41 b9 00 20 08 00    	mov    r9d,0x82000
   180096edb:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   180096ee0:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   180096ee5:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   180096eea:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   180096eee:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   180096ef2:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   180096ef6:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   180096efa:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   180096efe:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   180096f02:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   180096f06:	b8 09 00 00 00       	mov    eax,0x9
   180096f0b:	66 41 89 43 d8       	mov    WORD PTR [r11-0x28],ax
   180096f10:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   180096f15:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   180096f1a:	48 8d 05 e7 bb aa 02 	lea    rax,[rip+0x2aabbe7]        # 0x182b42b08
   180096f21:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180096f26:	e8 a5 45 1b 00       	call   0x18024b4d0
   180096f2b:	48 8d 0d 0e e0 89 02 	lea    rcx,[rip+0x289e00e]        # 0x182934f40
   180096f32:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   180096f39:	e9 7a 67 83 02       	jmp    0x1828cd6b8
