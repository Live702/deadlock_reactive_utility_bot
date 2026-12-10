
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001806127e0 <.text+0x6117e0>:
   1806127e0:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   1806127e5:	48 89 74 24 10       	mov    QWORD PTR [rsp+0x10],rsi
   1806127ea:	57                   	push   rdi
   1806127eb:	48 83 ec 60          	sub    rsp,0x60
   1806127ef:	4c 8b 0d 5a 97 3b 03 	mov    r9,QWORD PTR [rip+0x33b975a]        # 0x1839cbf50
   1806127f6:	48 8b f9             	mov    rdi,rcx
   1806127f9:	48 8b 89 40 0d 00 00 	mov    rcx,QWORD PTR [rcx+0xd40]
   180612800:	33 db                	xor    ebx,ebx
   180612802:	48 8b f2             	mov    rsi,rdx
   180612805:	48 85 c9             	test   rcx,rcx
   180612808:	74 4d                	je     0x180612857
   18061280a:	8b 49 48             	mov    ecx,DWORD PTR [rcx+0x48]
   18061280d:	83 f9 ff             	cmp    ecx,0xffffffff
   180612810:	74 45                	je     0x180612857
   180612812:	4d 85 c9             	test   r9,r9
   180612815:	74 40                	je     0x180612857
   180612817:	83 f9 fe             	cmp    ecx,0xfffffffe
   18061281a:	74 2e                	je     0x18061284a
   18061281c:	8b c1                	mov    eax,ecx
   18061281e:	25 ff 7f 00 00       	and    eax,0x7fff
   180612823:	8b d0                	mov    edx,eax
   180612825:	48 c1 e8 09          	shr    rax,0x9
   180612829:	4d 8b 04 c1          	mov    r8,QWORD PTR [r9+rax*8]
   18061282d:	4d 85 c0             	test   r8,r8
   180612830:	74 18                	je     0x18061284a
   180612832:	81 e2 ff 01 00 00    	and    edx,0x1ff
   180612838:	48 6b c2 70          	imul   rax,rdx,0x70
   18061283c:	49 03 c0             	add    rax,r8
   18061283f:	74 09                	je     0x18061284a
   180612841:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   180612844:	48 0f 45 c3          	cmovne rax,rbx
   180612848:	eb 03                	jmp    0x18061284d
   18061284a:	48 8b c3             	mov    rax,rbx
   18061284d:	48 85 c0             	test   rax,rax
   180612850:	74 05                	je     0x180612857
   180612852:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180612855:	eb 03                	jmp    0x18061285a
   180612857:	48 8b cb             	mov    rcx,rbx
   18061285a:	48 3b ce             	cmp    rcx,rsi
   18061285d:	0f 84 ef 00 00 00    	je     0x180612952
   180612863:	48 85 f6             	test   rsi,rsi
   180612866:	74 55                	je     0x1806128bd
   180612868:	8b 15 16 84 5b 03    	mov    edx,DWORD PTR [rip+0x35b8416]        # 0x183bcac84
   18061286e:	48 8d 05 5b 1a 4f 02 	lea    rax,[rip+0x24f1a5b]        # 0x182b042d0
   180612875:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   18061287a:	4c 8d 44 24 40       	lea    r8,[rsp+0x40]
   18061287f:	48 8d 05 f2 21 4f 02 	lea    rax,[rip+0x24f21f2]        # 0x182b04a78
   180612886:	48 c7 44 24 28 88 14 	mov    QWORD PTR [rsp+0x28],0x1488
   18061288d:	00 00 
   18061288f:	0f 10 44 24 20       	movups xmm0,XMMWORD PTR [rsp+0x20]
   180612894:	48 89 44 24 30       	mov    QWORD PTR [rsp+0x30],rax
   180612899:	48 8b cf             	mov    rcx,rdi
   18061289c:	f2 0f 10 4c 24 30    	movsd  xmm1,QWORD PTR [rsp+0x30]
   1806128a2:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   1806128a5:	0f 29 44 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm0
   1806128aa:	f2 0f 11 4c 24 50    	movsd  QWORD PTR [rsp+0x50],xmm1
   1806128b0:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   1806128b6:	4c 8b 0d 93 96 3b 03 	mov    r9,QWORD PTR [rip+0x33b9693]        # 0x1839cbf50
   1806128bd:	4c 8b 87 40 0d 00 00 	mov    r8,QWORD PTR [rdi+0xd40]
   1806128c4:	4d 85 c0             	test   r8,r8
   1806128c7:	74 4c                	je     0x180612915
   1806128c9:	41 8b 48 48          	mov    ecx,DWORD PTR [r8+0x48]
   1806128cd:	83 f9 ff             	cmp    ecx,0xffffffff
   1806128d0:	74 43                	je     0x180612915
   1806128d2:	4d 85 c9             	test   r9,r9
   1806128d5:	74 3e                	je     0x180612915
   1806128d7:	83 f9 fe             	cmp    ecx,0xfffffffe
   1806128da:	74 2e                	je     0x18061290a
   1806128dc:	8b c1                	mov    eax,ecx
   1806128de:	25 ff 7f 00 00       	and    eax,0x7fff
   1806128e3:	8b d0                	mov    edx,eax
   1806128e5:	48 c1 e8 09          	shr    rax,0x9
   1806128e9:	4d 8b 14 c1          	mov    r10,QWORD PTR [r9+rax*8]
   1806128ed:	4d 85 d2             	test   r10,r10
   1806128f0:	74 18                	je     0x18061290a
   1806128f2:	81 e2 ff 01 00 00    	and    edx,0x1ff
   1806128f8:	48 6b c2 70          	imul   rax,rdx,0x70
   1806128fc:	49 03 c2             	add    rax,r10
   1806128ff:	74 09                	je     0x18061290a
   180612901:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   180612904:	48 0f 45 c3          	cmovne rax,rbx
   180612908:	eb 03                	jmp    0x18061290d
   18061290a:	48 8b c3             	mov    rax,rbx
   18061290d:	48 85 c0             	test   rax,rax
   180612910:	74 03                	je     0x180612915
   180612912:	48 8b 18             	mov    rbx,QWORD PTR [rax]
   180612915:	49 8b 00             	mov    rax,QWORD PTR [r8]
   180612918:	48 8b d6             	mov    rdx,rsi
   18061291b:	49 8b c8             	mov    rcx,r8
   18061291e:	ff 90 00 01 00 00    	call   QWORD PTR [rax+0x100]
   180612924:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180612927:	4c 8b c6             	mov    r8,rsi
   18061292a:	48 8b d3             	mov    rdx,rbx
   18061292d:	48 8b cf             	mov    rcx,rdi
   180612930:	ff 90 a0 0d 00 00    	call   QWORD PTR [rax+0xda0]
   180612936:	48 85 f6             	test   rsi,rsi
   180612939:	74 20                	je     0x18061295b
   18061293b:	c6 87 69 0f 00 00 00 	mov    BYTE PTR [rdi+0xf69],0x0
   180612942:	48 8b 5c 24 70       	mov    rbx,QWORD PTR [rsp+0x70]
   180612947:	48 8b 74 24 78       	mov    rsi,QWORD PTR [rsp+0x78]
   18061294c:	48 83 c4 60          	add    rsp,0x60
   180612950:	5f                   	pop    rdi
   180612951:	c3                   	ret
   180612952:	48 85 f6             	test   rsi,rsi
   180612955:	0f 85 c9 00 00 00    	jne    0x180612a24
   18061295b:	44 8b 05 22 83 5b 03 	mov    r8d,DWORD PTR [rip+0x35b8322]        # 0x183bcac84
   180612962:	41 83 f8 ff          	cmp    r8d,0xffffffff
   180612966:	0f 84 b8 00 00 00    	je     0x180612a24
   18061296c:	80 bf 34 0d 00 00 00 	cmp    BYTE PTR [rdi+0xd34],0x0
   180612973:	41 b9 01 00 00 00    	mov    r9d,0x1
   180612979:	8b 05 d9 82 5b 03    	mov    eax,DWORD PTR [rip+0x35b82d9]        # 0x183bcac58
   18061297f:	74 5a                	je     0x1806129db
   180612981:	44 3b c0             	cmp    r8d,eax
   180612984:	0f 84 9a 00 00 00    	je     0x180612a24
   18061298a:	41 0f b7 c8          	movzx  ecx,r8w
   18061298e:	8b c1                	mov    eax,ecx
   180612990:	83 e1 1f             	and    ecx,0x1f
   180612993:	48 c1 e8 05          	shr    rax,0x5
   180612997:	48 8d 14 87          	lea    rdx,[rdi+rax*4]
   18061299b:	41 8b c1             	mov    eax,r9d
   18061299e:	d3 e0                	shl    eax,cl
   1806129a0:	f7 d0                	not    eax
   1806129a2:	21 82 e8 0c 00 00    	and    DWORD PTR [rdx+0xce8],eax
   1806129a8:	8b 05 aa 82 5b 03    	mov    eax,DWORD PTR [rip+0x35b82aa]        # 0x183bcac58
   1806129ae:	44 3b c0             	cmp    r8d,eax
   1806129b1:	74 71                	je     0x180612a24
   1806129b3:	41 0f b7 c8          	movzx  ecx,r8w
   1806129b7:	8b c1                	mov    eax,ecx
   1806129b9:	83 e1 1f             	and    ecx,0x1f
   1806129bc:	48 c1 e8 05          	shr    rax,0x5
   1806129c0:	41 d3 e1             	shl    r9d,cl
   1806129c3:	44 09 8c 87 0c 0d 00 	or     DWORD PTR [rdi+rax*4+0xd0c],r9d
   1806129ca:	00 
   1806129cb:	48 8b 5c 24 70       	mov    rbx,QWORD PTR [rsp+0x70]
   1806129d0:	48 8b 74 24 78       	mov    rsi,QWORD PTR [rsp+0x78]
   1806129d5:	48 83 c4 60          	add    rsp,0x60
   1806129d9:	5f                   	pop    rdi
   1806129da:	c3                   	ret
   1806129db:	44 3b c0             	cmp    r8d,eax
   1806129de:	74 44                	je     0x180612a24
   1806129e0:	41 0f b7 c8          	movzx  ecx,r8w
   1806129e4:	8b c1                	mov    eax,ecx
   1806129e6:	83 e1 1f             	and    ecx,0x1f
   1806129e9:	48 c1 e8 05          	shr    rax,0x5
   1806129ed:	48 8d 14 87          	lea    rdx,[rdi+rax*4]
   1806129f1:	41 8b c1             	mov    eax,r9d
   1806129f4:	d3 e0                	shl    eax,cl
   1806129f6:	f7 d0                	not    eax
   1806129f8:	21 82 58 0c 00 00    	and    DWORD PTR [rdx+0xc58],eax
   1806129fe:	8b 05 54 82 5b 03    	mov    eax,DWORD PTR [rip+0x35b8254]        # 0x183bcac58
   180612a04:	44 3b c0             	cmp    r8d,eax
   180612a07:	74 1b                	je     0x180612a24
   180612a09:	41 0f b7 c8          	movzx  ecx,r8w
   180612a0d:	8b c1                	mov    eax,ecx
   180612a0f:	83 e1 1f             	and    ecx,0x1f
   180612a12:	41 d3 e1             	shl    r9d,cl
   180612a15:	48 c1 e8 05          	shr    rax,0x5
   180612a19:	41 f7 d1             	not    r9d
   180612a1c:	44 21 8c 87 a0 0c 00 	and    DWORD PTR [rdi+rax*4+0xca0],r9d
   180612a23:	00 
   180612a24:	48 8b 5c 24 70       	mov    rbx,QWORD PTR [rsp+0x70]
   180612a29:	48 8b 74 24 78       	mov    rsi,QWORD PTR [rsp+0x78]
   180612a2e:	48 83 c4 60          	add    rsp,0x60
   180612a32:	5f                   	pop    rdi
   180612a33:	c3                   	ret
