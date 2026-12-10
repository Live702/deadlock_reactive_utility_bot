
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807fc6e0 <.text+0x7fb6e0>:
   1807fc6e0:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   1807fc6e5:	48 89 74 24 10       	mov    QWORD PTR [rsp+0x10],rsi
   1807fc6ea:	48 89 7c 24 18       	mov    QWORD PTR [rsp+0x18],rdi
   1807fc6ef:	4c 89 74 24 20       	mov    QWORD PTR [rsp+0x20],r14
   1807fc6f4:	55                   	push   rbp
   1807fc6f5:	48 8b ec             	mov    rbp,rsp
   1807fc6f8:	48 83 ec 60          	sub    rsp,0x60
   1807fc6fc:	48 8b d9             	mov    rbx,rcx
   1807fc6ff:	e8 0c 6f 53 00       	call   0x180d33610
   1807fc704:	48 8b 8b 68 18 00 00 	mov    rcx,QWORD PTR [rbx+0x1868]
   1807fc70b:	ba 2a 00 00 00       	mov    edx,0x2a
   1807fc710:	e8 db 3b 62 00       	call   0x180e202f0
   1807fc715:	84 c0                	test   al,al
   1807fc717:	75 15                	jne    0x1807fc72e
   1807fc719:	48 8b 8b 68 18 00 00 	mov    rcx,QWORD PTR [rbx+0x1868]
   1807fc720:	ba 2f 00 00 00       	mov    edx,0x2f
   1807fc725:	e8 c6 3b 62 00       	call   0x180e202f0
   1807fc72a:	84 c0                	test   al,al
   1807fc72c:	74 07                	je     0x1807fc735
   1807fc72e:	c6 83 98 18 00 00 01 	mov    BYTE PTR [rbx+0x1898],0x1
   1807fc735:	80 bb 98 18 00 00 00 	cmp    BYTE PTR [rbx+0x1898],0x0
   1807fc73c:	48 8d 35 7d 79 35 02 	lea    rsi,[rip+0x235797d]        # 0x182b540c0
   1807fc743:	4c 8d 35 46 7a 35 02 	lea    r14,[rip+0x2357a46]        # 0x182b54190
   1807fc74a:	74 69                	je     0x1807fc7b5
   1807fc74c:	48 8b 8b 68 18 00 00 	mov    rcx,QWORD PTR [rbx+0x1868]
   1807fc753:	ba 2a 00 00 00       	mov    edx,0x2a
   1807fc758:	e8 93 3b 62 00       	call   0x180e202f0
   1807fc75d:	84 c0                	test   al,al
   1807fc75f:	75 54                	jne    0x1807fc7b5
   1807fc761:	48 8b 8b 68 18 00 00 	mov    rcx,QWORD PTR [rbx+0x1868]
   1807fc768:	ba 2f 00 00 00       	mov    edx,0x2f
   1807fc76d:	e8 7e 3b 62 00       	call   0x180e202f0
   1807fc772:	84 c0                	test   al,al
   1807fc774:	75 3f                	jne    0x1807fc7b5
   1807fc776:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1807fc779:	4c 8d 45 e0          	lea    r8,[rbp-0x20]
   1807fc77d:	8b 15 65 6d f0 02    	mov    edx,DWORD PTR [rip+0x2f06d65]        # 0x1837034e8
   1807fc783:	48 8b cb             	mov    rcx,rbx
   1807fc786:	48 c7 45 c8 1f 02 00 	mov    QWORD PTR [rbp-0x38],0x21f
   1807fc78d:	00 
   1807fc78e:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
   1807fc792:	0f 10 45 c0          	movups xmm0,XMMWORD PTR [rbp-0x40]
   1807fc796:	4c 89 75 d0          	mov    QWORD PTR [rbp-0x30],r14
   1807fc79a:	f2 0f 10 4d d0       	movsd  xmm1,QWORD PTR [rbp-0x30]
   1807fc79f:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   1807fc7a3:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   1807fc7a8:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   1807fc7ae:	c6 83 98 18 00 00 00 	mov    BYTE PTR [rbx+0x1898],0x0
   1807fc7b5:	ba 11 00 00 00       	mov    edx,0x11
   1807fc7ba:	48 8b cb             	mov    rcx,rbx
   1807fc7bd:	e8 2e 3b 62 00       	call   0x180e202f0
   1807fc7c2:	84 c0                	test   al,al
   1807fc7c4:	74 38                	je     0x1807fc7fe
   1807fc7c6:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1807fc7c9:	4c 8d 45 e0          	lea    r8,[rbp-0x20]
   1807fc7cd:	8b 15 25 6d f0 02    	mov    edx,DWORD PTR [rip+0x2f06d25]        # 0x1837034f8
   1807fc7d3:	48 8b cb             	mov    rcx,rbx
   1807fc7d6:	48 c7 45 c8 26 02 00 	mov    QWORD PTR [rbp-0x38],0x226
   1807fc7dd:	00 
   1807fc7de:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
   1807fc7e2:	0f 10 45 c0          	movups xmm0,XMMWORD PTR [rbp-0x40]
   1807fc7e6:	4c 89 75 d0          	mov    QWORD PTR [rbp-0x30],r14
   1807fc7ea:	f2 0f 10 4d d0       	movsd  xmm1,QWORD PTR [rbp-0x30]
   1807fc7ef:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   1807fc7f3:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   1807fc7f8:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   1807fc7fe:	ba 9b 00 00 00       	mov    edx,0x9b
   1807fc803:	48 8b cb             	mov    rcx,rbx
   1807fc806:	e8 e5 3a 62 00       	call   0x180e202f0
   1807fc80b:	84 c0                	test   al,al
   1807fc80d:	74 38                	je     0x1807fc847
   1807fc80f:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1807fc812:	4c 8d 45 e0          	lea    r8,[rbp-0x20]
   1807fc816:	8b 15 e4 6c f0 02    	mov    edx,DWORD PTR [rip+0x2f06ce4]        # 0x183703500
   1807fc81c:	48 8b cb             	mov    rcx,rbx
   1807fc81f:	48 c7 45 c8 2b 02 00 	mov    QWORD PTR [rbp-0x38],0x22b
   1807fc826:	00 
   1807fc827:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
   1807fc82b:	0f 10 45 c0          	movups xmm0,XMMWORD PTR [rbp-0x40]
   1807fc82f:	4c 89 75 d0          	mov    QWORD PTR [rbp-0x30],r14
   1807fc833:	f2 0f 10 4d d0       	movsd  xmm1,QWORD PTR [rbp-0x30]
   1807fc838:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   1807fc83c:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   1807fc841:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   1807fc847:	48 8b 8b 68 18 00 00 	mov    rcx,QWORD PTR [rbx+0x1868]
   1807fc84e:	e8 5d da bb ff       	call   0x1803ba2b0
   1807fc853:	0f 57 c9             	xorps  xmm1,xmm1
   1807fc856:	0f 2e c1             	ucomiss xmm0,xmm1
   1807fc859:	7a 3a                	jp     0x1807fc895
   1807fc85b:	75 38                	jne    0x1807fc895
   1807fc85d:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1807fc860:	4c 8d 45 e0          	lea    r8,[rbp-0x20]
   1807fc864:	8b 15 82 6c f0 02    	mov    edx,DWORD PTR [rip+0x2f06c82]        # 0x1837034ec
   1807fc86a:	48 8b cb             	mov    rcx,rbx
   1807fc86d:	48 c7 45 c8 30 02 00 	mov    QWORD PTR [rbp-0x38],0x230
   1807fc874:	00 
   1807fc875:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
   1807fc879:	0f 10 45 c0          	movups xmm0,XMMWORD PTR [rbp-0x40]
   1807fc87d:	4c 89 75 d0          	mov    QWORD PTR [rbp-0x30],r14
   1807fc881:	f2 0f 10 4d d0       	movsd  xmm1,QWORD PTR [rbp-0x30]
   1807fc886:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   1807fc88a:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   1807fc88f:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   1807fc895:	4c 8d 5c 24 60       	lea    r11,[rsp+0x60]
   1807fc89a:	49 8b 5b 10          	mov    rbx,QWORD PTR [r11+0x10]
   1807fc89e:	49 8b 73 18          	mov    rsi,QWORD PTR [r11+0x18]
   1807fc8a2:	49 8b 7b 20          	mov    rdi,QWORD PTR [r11+0x20]
   1807fc8a6:	4d 8b 73 28          	mov    r14,QWORD PTR [r11+0x28]
   1807fc8aa:	49 8b e3             	mov    rsp,r11
   1807fc8ad:	5d                   	pop    rbp
   1807fc8ae:	c3                   	ret
