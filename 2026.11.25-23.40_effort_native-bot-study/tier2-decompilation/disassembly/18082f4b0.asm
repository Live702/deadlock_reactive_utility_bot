
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082f4b0 <.text+0x82e4b0>:
   18082f4b0:	48 89 58 e8          	mov    QWORD PTR [rax-0x18],rbx
   18082f4b4:	48 8b f1             	mov    rsi,rcx
   18082f4b7:	48 8b 89 70 18 00 00 	mov    rcx,QWORD PTR [rcx+0x1870]
   18082f4be:	33 d2                	xor    edx,edx
   18082f4c0:	48 89 78 e0          	mov    QWORD PTR [rax-0x20],rdi
   18082f4c4:	4c 89 70 d0          	mov    QWORD PTR [rax-0x30],r14
   18082f4c8:	44 0f 29 40 98       	movaps XMMWORD PTR [rax-0x68],xmm8
   18082f4cd:	e8 8e fb 01 00       	call   0x18084f060
   18082f4d2:	48 8d 55 67          	lea    rdx,[rbp+0x67]
   18082f4d6:	48 8b ce             	mov    rcx,rsi
   18082f4d9:	e8 a2 d0 ca 01       	call   0x1824dc580
   18082f4de:	48 8b 05 1b 49 ff 02 	mov    rax,QWORD PTR [rip+0x2ff491b]        # 0x183823e00
   18082f4e5:	45 0f 57 c0          	xorps  xmm8,xmm8
   18082f4e9:	48 8b 0d 60 33 43 03 	mov    rcx,QWORD PTR [rip+0x3433360]        # 0x183c62850
   18082f4f0:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
   18082f4f3:	03 45 67             	add    eax,DWORD PTR [rbp+0x67]
   18082f4f6:	99                   	cdq
   18082f4f7:	f7 79 58             	idiv   DWORD PTR [rcx+0x58]
   18082f4fa:	85 d2                	test   edx,edx
   18082f4fc:	0f 85 76 01 00 00    	jne    0x18082f678
   18082f502:	0f b6 9e 48 03 00 00 	movzx  ebx,BYTE PTR [rsi+0x348]
   18082f509:	48 8b ce             	mov    rcx,rsi
   18082f50c:	e8 6f 01 5f 00       	call   0x180e1f680
   18082f511:	3a 98 48 03 00 00    	cmp    bl,BYTE PTR [rax+0x348]
   18082f517:	74 1e                	je     0x18082f537
   18082f519:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   18082f51c:	48 8b ce             	mov    rcx,rsi
   18082f51f:	48 8b 98 48 03 00 00 	mov    rbx,QWORD PTR [rax+0x348]
   18082f526:	e8 55 01 5f 00       	call   0x180e1f680
   18082f52b:	48 8b ce             	mov    rcx,rsi
   18082f52e:	0f b6 90 48 03 00 00 	movzx  edx,BYTE PTR [rax+0x348]
   18082f535:	ff d3                	call   rbx
   18082f537:	48 8b 8e 70 18 00 00 	mov    rcx,QWORD PTR [rsi+0x1870]
   18082f53e:	e8 4d 82 fd ff       	call   0x180807790
   18082f543:	48 8b 8e 70 18 00 00 	mov    rcx,QWORD PTR [rsi+0x1870]
   18082f54a:	e8 e1 cc fc ff       	call   0x1807fc230
   18082f54f:	48 8b 8e 70 18 00 00 	mov    rcx,QWORD PTR [rsi+0x1870]
   18082f556:	48 8d 96 c0 17 00 00 	lea    rdx,[rsi+0x17c0]
   18082f55d:	e8 0e 01 01 00       	call   0x18083f670
   18082f562:	84 c0                	test   al,al
   18082f564:	0f 85 0e 01 00 00    	jne    0x18082f678
   18082f56a:	48 8b be 70 18 00 00 	mov    rdi,QWORD PTR [rsi+0x1870]
   18082f571:	38 87 a0 4b 00 00    	cmp    BYTE PTR [rdi+0x4ba0],al
   18082f577:	74 49                	je     0x18082f5c2
   18082f579:	48 8b 47 18          	mov    rax,QWORD PTR [rdi+0x18]
   18082f57d:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   18082f581:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   18082f585:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18082f588:	e8 93 ed 1d 00       	call   0x180a0e320
   18082f58d:	48 8b 87 98 4b 00 00 	mov    rax,QWORD PTR [rdi+0x4b98]
   18082f594:	48 8d 97 a4 4b 00 00 	lea    rdx,[rdi+0x4ba4]
   18082f59b:	48 8d 4d 77          	lea    rcx,[rbp+0x77]
   18082f59f:	f3 0f 10 50 0c       	movss  xmm2,DWORD PTR [rax+0xc]
   18082f5a4:	e8 d7 2a a2 ff       	call   0x180252080
   18082f5a9:	4c 8b c0             	mov    r8,rax
   18082f5ac:	48 8d 55 67          	lea    rdx,[rbp+0x67]
   18082f5b0:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   18082f5b4:	e8 07 44 a2 ff       	call   0x1802539c0
   18082f5b9:	80 38 ff             	cmp    BYTE PTR [rax],0xff
   18082f5bc:	0f 84 b6 00 00 00    	je     0x18082f678
   18082f5c2:	48 8b 87 98 4b 00 00 	mov    rax,QWORD PTR [rdi+0x4b98]
   18082f5c9:	f3 0f 10 90 c8 00 00 	movss  xmm2,DWORD PTR [rax+0xc8]
   18082f5d0:	00 
   18082f5d1:	41 0f 2e d0          	ucomiss xmm2,xmm8
   18082f5d5:	7a 06                	jp     0x18082f5dd
   18082f5d7:	0f 84 9b 00 00 00    	je     0x18082f678
