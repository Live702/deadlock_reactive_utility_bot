
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d48580 <.text+0xd47580>:
   180d48580:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   180d48585:	48 89 6c 24 10       	mov    QWORD PTR [rsp+0x10],rbp
   180d4858a:	48 89 74 24 18       	mov    QWORD PTR [rsp+0x18],rsi
   180d4858f:	57                   	push   rdi
   180d48590:	41 56                	push   r14
   180d48592:	41 57                	push   r15
   180d48594:	48 83 ec 30          	sub    rsp,0x30
   180d48598:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180d4859b:	48 8b ea             	mov    rbp,rdx
   180d4859e:	0f 29 74 24 20       	movaps XMMWORD PTR [rsp+0x20],xmm6
   180d485a3:	4c 8b f1             	mov    r14,rcx
   180d485a6:	ff 90 28 10 00 00    	call   QWORD PTR [rax+0x1028]
   180d485ac:	33 db                	xor    ebx,ebx
   180d485ae:	0f 28 f0             	movaps xmm6,xmm0
   180d485b1:	39 5d 00             	cmp    DWORD PTR [rbp+0x0],ebx
   180d485b4:	7e 33                	jle    0x180d485e9
   180d485b6:	8b fb                	mov    edi,ebx
   180d485b8:	0f 1f 84 00 00 00 00 	nop    DWORD PTR [rax+rax*1+0x0]
   180d485bf:	00 
   180d485c0:	48 8b 45 08          	mov    rax,QWORD PTR [rbp+0x8]
   180d485c4:	0f 28 d6             	movaps xmm2,xmm6
   180d485c7:	49 8b ce             	mov    rcx,r14
   180d485ca:	4c 8b 3c 07          	mov    r15,QWORD PTR [rdi+rax*1]
   180d485ce:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180d485d1:	49 8b d7             	mov    rdx,r15
   180d485d4:	ff 90 30 10 00 00    	call   QWORD PTR [rax+0x1030]
   180d485da:	84 c0                	test   al,al
   180d485dc:	75 30                	jne    0x180d4860e
   180d485de:	ff c3                	inc    ebx
   180d485e0:	48 83 c7 10          	add    rdi,0x10
   180d485e4:	3b 5d 00             	cmp    ebx,DWORD PTR [rbp+0x0]
   180d485e7:	7c d7                	jl     0x180d485c0
   180d485e9:	48 8b 45 08          	mov    rax,QWORD PTR [rbp+0x8]
   180d485ed:	48 8b 00             	mov    rax,QWORD PTR [rax]
   180d485f0:	48 8b 5c 24 50       	mov    rbx,QWORD PTR [rsp+0x50]
   180d485f5:	48 8b 6c 24 58       	mov    rbp,QWORD PTR [rsp+0x58]
   180d485fa:	48 8b 74 24 60       	mov    rsi,QWORD PTR [rsp+0x60]
   180d485ff:	0f 28 74 24 20       	movaps xmm6,XMMWORD PTR [rsp+0x20]
   180d48604:	48 83 c4 30          	add    rsp,0x30
   180d48608:	41 5f                	pop    r15
   180d4860a:	41 5e                	pop    r14
   180d4860c:	5f                   	pop    rdi
   180d4860d:	c3                   	ret
   180d4860e:	49 8b c7             	mov    rax,r15
   180d48611:	eb dd                	jmp    0x180d485f0
