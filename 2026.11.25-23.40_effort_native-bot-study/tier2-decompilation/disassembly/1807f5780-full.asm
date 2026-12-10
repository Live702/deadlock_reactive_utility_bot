
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807f5780 <.text+0x7f4780>:
   1807f5780:	48 89 5c 24 18       	mov    QWORD PTR [rsp+0x18],rbx
   1807f5785:	55                   	push   rbp
   1807f5786:	56                   	push   rsi
   1807f5787:	41 54                	push   r12
   1807f5789:	41 56                	push   r14
   1807f578b:	41 57                	push   r15
   1807f578d:	48 81 ec b0 00 00 00 	sub    rsp,0xb0
   1807f5794:	4c 8b f2             	mov    r14,rdx
   1807f5797:	4c 8b f9             	mov    r15,rcx
   1807f579a:	48 8b 89 68 18 00 00 	mov    rcx,QWORD PTR [rcx+0x1868]
   1807f57a1:	ba 9b 00 00 00       	mov    edx,0x9b
   1807f57a6:	e8 45 ab 62 00       	call   0x180e202f0
   1807f57ab:	84 c0                	test   al,al
   1807f57ad:	0f 84 a2 01 00 00    	je     0x1807f5955
   1807f57b3:	48 8b 1d ae e2 46 03 	mov    rbx,QWORD PTR [rip+0x346e2ae]        # 0x183c63a68
   1807f57ba:	45 33 e4             	xor    r12d,r12d
   1807f57bd:	49 8b af 68 18 00 00 	mov    rbp,QWORD PTR [r15+0x1868]
   1807f57c4:	41 8b f4             	mov    esi,r12d
   1807f57c7:	48 85 db             	test   rbx,rbx
   1807f57ca:	0f 84 85 01 00 00    	je     0x1807f5955

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807f57d0 <.text+0x7f47d0>:
   1807f57d0:	48 89 bc 24 e8 00 00 	mov    QWORD PTR [rsp+0xe8],rdi
   1807f57d7:	00 
   1807f57d8:	0f 29 b4 24 a0 00 00 	movaps XMMWORD PTR [rsp+0xa0],xmm6
   1807f57df:	00 
   1807f57e0:	44 38 63 dc          	cmp    BYTE PTR [rbx-0x24],r12b
   1807f57e4:	75 51                	jne    0x1807f5837
   1807f57e6:	48 85 f6             	test   rsi,rsi
   1807f57e9:	74 40                	je     0x1807f582b
   1807f57eb:	4c 89 64 24 28       	mov    QWORD PTR [rsp+0x28],r12
   1807f57f0:	45 33 c9             	xor    r9d,r9d
   1807f57f3:	4c 8b c5             	mov    r8,rbp
   1807f57f6:	4c 89 64 24 20       	mov    QWORD PTR [rsp+0x20],r12
   1807f57fb:	33 d2                	xor    edx,edx
   1807f57fd:	48 8b ce             	mov    rcx,rsi
   1807f5800:	e8 2b fa 61 00       	call   0x180e15230
   1807f5805:	45 33 c9             	xor    r9d,r9d
   1807f5808:	4c 89 64 24 28       	mov    QWORD PTR [rsp+0x28],r12
   1807f580d:	4c 8b c5             	mov    r8,rbp
   1807f5810:	4c 89 64 24 20       	mov    QWORD PTR [rsp+0x20],r12
   1807f5815:	33 d2                	xor    edx,edx
   1807f5817:	48 8d 8b 00 f6 ff ff 	lea    rcx,[rbx-0xa00]
   1807f581e:	0f 28 f0             	movaps xmm6,xmm0
   1807f5821:	e8 0a fa 61 00       	call   0x180e15230
   1807f5826:	0f 2f f0             	comiss xmm6,xmm0
   1807f5829:	76 07                	jbe    0x1807f5832
   1807f582b:	48 8d b3 00 f6 ff ff 	lea    rsi,[rbx-0xa00]
   1807f5832:	48 85 db             	test   rbx,rbx
   1807f5835:	74 09                	je     0x1807f5840
   1807f5837:	48 8b 5b 08          	mov    rbx,QWORD PTR [rbx+0x8]
   1807f583b:	48 85 db             	test   rbx,rbx
   1807f583e:	75 a0                	jne    0x1807f57e0
   1807f5840:	0f 28 b4 24 a0 00 00 	movaps xmm6,XMMWORD PTR [rsp+0xa0]
   1807f5847:	00 
   1807f5848:	48 8b bc 24 e8 00 00 	mov    rdi,QWORD PTR [rsp+0xe8]
   1807f584f:	00 
   1807f5850:	48 85 f6             	test   rsi,rsi
   1807f5853:	0f 84 fc 00 00 00    	je     0x1807f5955

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807f5859 <.text+0x7f4859>:
   1807f5859:	48 8b ce             	mov    rcx,rsi
   1807f585c:	e8 2f 73 62 00       	call   0x180e1cb90
   1807f5861:	0f 57 c0             	xorps  xmm0,xmm0
   1807f5864:	48 c7 44 24 68 00 00 	mov    QWORD PTR [rsp+0x68],0x41800000
   1807f586b:	80 41 
   1807f586d:	4c 8d 4c 24 40       	lea    r9,[rsp+0x40]
   1807f5872:	48 c7 44 24 70 ff ff 	mov    QWORD PTR [rsp+0x70],0xffffffffffffffff
   1807f5879:	ff ff 
   1807f587b:	4c 8d 84 24 e0 00 00 	lea    r8,[rsp+0xe0]
   1807f5882:	00 
   1807f5883:	48 c7 44 24 78 00 00 	mov    QWORD PTR [rsp+0x78],0x20000
   1807f588a:	02 00 
   1807f588c:	f3 0f 10 48 04       	movss  xmm1,DWORD PTR [rax+0x4]
   1807f5891:	49 8b d6             	mov    rdx,r14
   1807f5894:	f3 0f 10 50 08       	movss  xmm2,DWORD PTR [rax+0x8]
   1807f5899:	f3 0f 58 c8          	addss  xmm1,xmm0
   1807f589d:	f3 0f 10 18          	movss  xmm3,DWORD PTR [rax]
   1807f58a1:	f3 0f 58 15 f7 1a 1e 	addss  xmm2,DWORD PTR [rip+0x21e1af7]        # 0x1829d73a0
   1807f58a8:	02 
   1807f58a9:	f3 0f 58 d8          	addss  xmm3,xmm0
   1807f58ad:	c6 84 24 90 00 00 00 	mov    BYTE PTR [rsp+0x90],0x1
   1807f58b4:	01 
   1807f58b5:	66 0f 6f 05 23 3f 30 	movdqa xmm0,XMMWORD PTR [rip+0x2303f23]        # 0x182af97e0
   1807f58bc:	02 
   1807f58bd:	0f 11 44 24 50       	movups XMMWORD PTR [rsp+0x50],xmm0
   1807f58c2:	0f 57 c0             	xorps  xmm0,xmm0
   1807f58c5:	0f 14 d9             	unpcklps xmm3,xmm1
   1807f58c8:	f2 41 0f 11 1e       	movsd  QWORD PTR [r14],xmm3
   1807f58cd:	f3 41 0f 11 56 08    	movss  DWORD PTR [r14+0x8],xmm2
   1807f58d3:	f3 0f 10 15 45 92 09 	movss  xmm2,DWORD PTR [rip+0x3099245]        # 0x18388eb20
   1807f58da:	03 
   1807f58db:	41 8b 87 6c 0b 00 00 	mov    eax,DWORD PTR [r15+0xb6c]
   1807f58e2:	0f 28 ca             	movaps xmm1,xmm2
   1807f58e5:	f3 0f 59 0d 43 1a 1e 	mulss  xmm1,DWORD PTR [rip+0x21e1a43]        # 0x1829d7330
   1807f58ec:	02 
   1807f58ed:	48 8b 0d 04 45 d5 03 	mov    rcx,QWORD PTR [rip+0x3d54504]        # 0x184549df8
   1807f58f4:	89 84 24 e0 00 00 00 	mov    DWORD PTR [rsp+0xe0],eax
   1807f58fb:	48 8d 44 24 50       	lea    rax,[rsp+0x50]
   1807f5900:	48 89 44 24 30       	mov    QWORD PTR [rsp+0x30],rax
   1807f5905:	f3 0f 58 0d f3 12 31 	addss  xmm1,DWORD PTR [rip+0x23112f3]        # 0x182b06c00
   1807f590c:	02 
   1807f590d:	f3 0f 7f 84 24 80 00 	movdqu XMMWORD PTR [rsp+0x80],xmm0
   1807f5914:	00 00 
   1807f5916:	f3 0f 10 05 52 88 2c 	movss  xmm0,DWORD PTR [rip+0x22c8852]        # 0x182abe170
   1807f591d:	02 
   1807f591e:	f3 0f 11 44 24 28    	movss  DWORD PTR [rsp+0x28],xmm0
   1807f5924:	f3 0f 11 4c 24 60    	movss  DWORD PTR [rsp+0x60],xmm1
   1807f592a:	f3 0f 11 54 24 64    	movss  DWORD PTR [rsp+0x64],xmm2
   1807f5930:	44 89 64 24 20       	mov    DWORD PTR [rsp+0x20],r12d
   1807f5935:	e8 c6 28 d5 ff       	call   0x180548200
   1807f593a:	84 c0                	test   al,al
   1807f593c:	74 13                	je     0x1807f5951
   1807f593e:	f2 0f 10 44 24 40    	movsd  xmm0,QWORD PTR [rsp+0x40]
   1807f5944:	8b 44 24 48          	mov    eax,DWORD PTR [rsp+0x48]
   1807f5948:	f2 41 0f 11 06       	movsd  QWORD PTR [r14],xmm0
   1807f594d:	41 89 46 08          	mov    DWORD PTR [r14+0x8],eax
   1807f5951:	b0 01                	mov    al,0x1
   1807f5953:	eb 02                	jmp    0x1807f5957
   1807f5955:	32 c0                	xor    al,al
   1807f5957:	48 8b 9c 24 f0 00 00 	mov    rbx,QWORD PTR [rsp+0xf0]
   1807f595e:	00 
   1807f595f:	48 81 c4 b0 00 00 00 	add    rsp,0xb0
   1807f5966:	41 5f                	pop    r15
   1807f5968:	41 5e                	pop    r14
   1807f596a:	41 5c                	pop    r12
   1807f596c:	5e                   	pop    rsi
   1807f596d:	5d                   	pop    rbp
   1807f596e:	c3                   	ret
