
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180096ab0 <.text+0x95ab0>:
   180096ab0:	4c 8b dc             	mov    r11,rsp
   180096ab3:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   180096aba:	f3 0f 10 15 26 36 ac 	movss  xmm2,DWORD PTR [rip+0x2ac3626]        # 0x182b5a0e8
   180096ac1:	02 
   180096ac2:	48 8d 15 77 c1 aa 02 	lea    rdx,[rip+0x2aac177]        # 0x182b42c40
   180096ac9:	33 c0                	xor    eax,eax
   180096acb:	48 8d 0d 66 bd bc 03 	lea    rcx,[rip+0x3bcbd66]        # 0x183c62838
   180096ad2:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   180096ad6:	0f 57 c0             	xorps  xmm0,xmm0
   180096ad9:	66 89 44 24 34       	mov    WORD PTR [rsp+0x34],ax
   180096ade:	0f 57 c9             	xorps  xmm1,xmm1
   180096ae1:	88 44 24 36          	mov    BYTE PTR [rsp+0x36],al
   180096ae5:	41 b9 00 20 08 00    	mov    r9d,0x82000
   180096aeb:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   180096af0:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   180096af5:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   180096afa:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   180096afe:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   180096b02:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   180096b06:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   180096b0a:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   180096b0e:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   180096b12:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   180096b16:	b8 09 00 00 00       	mov    eax,0x9
   180096b1b:	66 41 89 43 d8       	mov    WORD PTR [r11-0x28],ax
   180096b20:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   180096b25:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   180096b2a:	48 8d 05 75 a4 92 02 	lea    rax,[rip+0x292a475]        # 0x1829c0fa6
   180096b31:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180096b36:	e8 95 49 1b 00       	call   0x18024b4d0
   180096b3b:	48 8d 0d 3e e3 89 02 	lea    rcx,[rip+0x289e33e]        # 0x182934e80
   180096b42:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   180096b49:	e9 6a 6b 83 02       	jmp    0x1828cd6b8
