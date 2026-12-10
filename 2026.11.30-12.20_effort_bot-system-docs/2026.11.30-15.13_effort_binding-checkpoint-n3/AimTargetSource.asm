
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082d7a0 <.text+0x82c7a0>:
   18082d7a0:	48 89 74 24 18       	mov    QWORD PTR [rsp+0x18],rsi
   18082d7a5:	57                   	push   rdi
   18082d7a6:	48 83 ec 30          	sub    rsp,0x30
   18082d7aa:	48 8b f1             	mov    rsi,rcx
   18082d7ad:	33 ff                	xor    edi,edi
   18082d7af:	e8 5c b3 03 00       	call   0x180868b10
   18082d7b4:	84 c0                	test   al,al
   18082d7b6:	74 0b                	je     0x18082d7c3
   18082d7b8:	48 8b ce             	mov    rcx,rsi
   18082d7bb:	e8 40 88 dc ff       	call   0x1805f6000
   18082d7c0:	48 8b f8             	mov    rdi,rax
   18082d7c3:	48 8b 8e 68 18 00 00 	mov    rcx,QWORD PTR [rsi+0x1868]
   18082d7ca:	48 8b 11             	mov    rdx,QWORD PTR [rcx]
   18082d7cd:	ff 92 48 06 00 00    	call   QWORD PTR [rdx+0x648]
   18082d7d3:	48 85 c0             	test   rax,rax
   18082d7d6:	0f 84 3b 01 00 00    	je     0x18082d917
   18082d7dc:	48 8d 8e 08 0e 00 00 	lea    rcx,[rsi+0xe08]
   18082d7e3:	45 33 c0             	xor    r8d,r8d
   18082d7e6:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   18082d7eb:	e8 80 58 ec ff       	call   0x1806f3070
   18082d7f0:	48 8b 44 24 40       	mov    rax,QWORD PTR [rsp+0x40]
   18082d7f5:	48 3b 05 cc cb 46 03 	cmp    rax,QWORD PTR [rip+0x346cbcc]        # 0x183c9a3c8
   18082d7fc:	74 16                	je     0x18082d814
   18082d7fe:	48 3b 05 8b cb 46 03 	cmp    rax,QWORD PTR [rip+0x346cb8b]        # 0x183c9a390
   18082d805:	74 0d                	je     0x18082d814
   18082d807:	48 3b 05 92 cb 46 03 	cmp    rax,QWORD PTR [rip+0x346cb92]        # 0x183c9a3a0
   18082d80e:	0f 85 03 01 00 00    	jne    0x18082d917
   18082d814:	0f 29 74 24 20       	movaps XMMWORD PTR [rsp+0x20],xmm6
   18082d819:	f3 0f 10 35 9b de 1c 	movss  xmm6,DWORD PTR [rip+0x21cde9b]        # 0x1829fb6bc
   18082d820:	02 
   18082d821:	48 85 ff             	test   rdi,rdi
   18082d824:	74 58                	je     0x18082d87e
   18082d826:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   18082d829:	48 8b cf             	mov    rcx,rdi
   18082d82c:	ff 90 30 05 00 00    	call   QWORD PTR [rax+0x530]
   18082d832:	84 c0                	test   al,al
   18082d834:	74 48                	je     0x18082d87e
   18082d836:	48 8b cf             	mov    rcx,rdi
   18082d839:	48 89 5c 24 48       	mov    QWORD PTR [rsp+0x48],rbx
   18082d83e:	e8 4d bc 60 00       	call   0x180e39490
   18082d843:	48 8b ce             	mov    rcx,rsi
   18082d846:	48 8b d8             	mov    rbx,rax
   18082d849:	e8 42 bc 60 00       	call   0x180e39490
   18082d84e:	f3 0f 10 4b 04       	movss  xmm1,DWORD PTR [rbx+0x4]
   18082d853:	f3 0f 10 03          	movss  xmm0,DWORD PTR [rbx]
   18082d857:	48 8b 5c 24 48       	mov    rbx,QWORD PTR [rsp+0x48]
   18082d85c:	f3 0f 5c 48 04       	subss  xmm1,DWORD PTR [rax+0x4]
   18082d861:	f3 0f 5c 00          	subss  xmm0,DWORD PTR [rax]
   18082d865:	f3 0f 59 c9          	mulss  xmm1,xmm1
   18082d869:	f3 0f 59 c0          	mulss  xmm0,xmm0
   18082d86d:	f3 0f 58 c8          	addss  xmm1,xmm0
   18082d871:	0f 28 f1             	movaps xmm6,xmm1
   18082d874:	f3 0f 11 4c 24 40    	movss  DWORD PTR [rsp+0x40],xmm1
   18082d87a:	f3 0f 51 f1          	sqrtss xmm6,xmm1
   18082d87e:	48 8b 8e 70 18 00 00 	mov    rcx,QWORD PTR [rsi+0x1870]
   18082d885:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   18082d88a:	0f 28 d6             	movaps xmm2,xmm6
   18082d88d:	e8 6e 61 ff ff       	call   0x180823a00
   18082d892:	8b 44 24 40          	mov    eax,DWORD PTR [rsp+0x40]
   18082d896:	0f 28 74 24 20       	movaps xmm6,XMMWORD PTR [rsp+0x20]
   18082d89b:	83 f8 ff             	cmp    eax,0xffffffff
   18082d89e:	74 77                	je     0x18082d917
   18082d8a0:	4c 8b 05 99 28 1d 03 	mov    r8,QWORD PTR [rip+0x31d2899]        # 0x183a00140
   18082d8a7:	4d 85 c0             	test   r8,r8
   18082d8aa:	74 6b                	je     0x18082d917
   18082d8ac:	83 f8 fe             	cmp    eax,0xfffffffe
   18082d8af:	74 66                	je     0x18082d917
   18082d8b1:	8b d0                	mov    edx,eax
   18082d8b3:	81 e2 ff 7f 00 00    	and    edx,0x7fff
   18082d8b9:	8b ca                	mov    ecx,edx
   18082d8bb:	48 c1 e9 09          	shr    rcx,0x9
   18082d8bf:	4d 8b 0c c8          	mov    r9,QWORD PTR [r8+rcx*8]
   18082d8c3:	4d 85 c9             	test   r9,r9
   18082d8c6:	74 4f                	je     0x18082d917
   18082d8c8:	8b ca                	mov    ecx,edx
   18082d8ca:	81 e1 ff 01 00 00    	and    ecx,0x1ff
   18082d8d0:	48 6b d1 70          	imul   rdx,rcx,0x70
   18082d8d4:	49 03 d1             	add    rdx,r9
   18082d8d7:	74 3e                	je     0x18082d917
   18082d8d9:	39 42 10             	cmp    DWORD PTR [rdx+0x10],eax
   18082d8dc:	75 39                	jne    0x18082d917
   18082d8de:	83 f8 fe             	cmp    eax,0xfffffffe
   18082d8e1:	74 32                	je     0x18082d915
   18082d8e3:	8b c8                	mov    ecx,eax
   18082d8e5:	81 e1 ff 7f 00 00    	and    ecx,0x7fff
   18082d8eb:	8b d1                	mov    edx,ecx
   18082d8ed:	81 e1 ff 01 00 00    	and    ecx,0x1ff
   18082d8f3:	48 6b f9 70          	imul   rdi,rcx,0x70
   18082d8f7:	48 c1 ea 09          	shr    rdx,0x9
   18082d8fb:	49 03 3c d0          	add    rdi,QWORD PTR [r8+rdx*8]
   18082d8ff:	39 47 10             	cmp    DWORD PTR [rdi+0x10],eax
   18082d902:	75 11                	jne    0x18082d915
   18082d904:	48 8b 3f             	mov    rdi,QWORD PTR [rdi]
   18082d907:	48 8b c7             	mov    rax,rdi
   18082d90a:	48 8b 74 24 50       	mov    rsi,QWORD PTR [rsp+0x50]
   18082d90f:	48 83 c4 30          	add    rsp,0x30
   18082d913:	5f                   	pop    rdi
   18082d914:	c3                   	ret
   18082d915:	33 ff                	xor    edi,edi
   18082d917:	48 8b 74 24 50       	mov    rsi,QWORD PTR [rsp+0x50]
   18082d91c:	48 8b c7             	mov    rax,rdi
   18082d91f:	48 83 c4 30          	add    rsp,0x30
   18082d923:	5f                   	pop    rdi
   18082d924:	c3                   	ret
