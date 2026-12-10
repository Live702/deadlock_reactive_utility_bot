
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807f5970 <.text+0x7f4970>:
   1807f5970:	48 89 5c 24 10       	mov    QWORD PTR [rsp+0x10],rbx
   1807f5975:	48 89 6c 24 18       	mov    QWORD PTR [rsp+0x18],rbp
   1807f597a:	56                   	push   rsi
   1807f597b:	57                   	push   rdi
   1807f597c:	41 56                	push   r14
   1807f597e:	48 81 ec b0 00 00 00 	sub    rsp,0xb0
   1807f5985:	4c 8b f2             	mov    r14,rdx
   1807f5988:	0f 29 b4 24 a0 00 00 	movaps XMMWORD PTR [rsp+0xa0],xmm6
   1807f598f:	00 
   1807f5990:	48 8b e9             	mov    rbp,rcx
   1807f5993:	ba 36 00 00 00       	mov    edx,0x36
   1807f5998:	48 8b 89 68 18 00 00 	mov    rcx,QWORD PTR [rcx+0x1868]
   1807f599f:	e8 4c a9 62 00       	call   0x180e202f0
   1807f59a4:	84 c0                	test   al,al
   1807f59a6:	0f 84 7f 02 00 00    	je     0x1807f5c2b
   1807f59ac:	48 8b 8d 70 18 00 00 	mov    rcx,QWORD PTR [rbp+0x1870]
   1807f59b3:	e8 28 88 fe ff       	call   0x1807de1e0
   1807f59b8:	84 c0                	test   al,al
   1807f59ba:	0f 85 6b 02 00 00    	jne    0x1807f5c2b
   1807f59c0:	48 8b cd             	mov    rcx,rbp
   1807f59c3:	e8 08 a4 df ff       	call   0x1805efdd0
   1807f59c8:	48 85 c0             	test   rax,rax
   1807f59cb:	74 7c                	je     0x1807f5a49
   1807f59cd:	48 8b cd             	mov    rcx,rbp
   1807f59d0:	e8 fb a3 df ff       	call   0x1805efdd0
   1807f59d5:	48 8b c8             	mov    rcx,rax
   1807f59d8:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   1807f59db:	ff 92 30 05 00 00    	call   QWORD PTR [rdx+0x530]
   1807f59e1:	84 c0                	test   al,al
   1807f59e3:	74 64                	je     0x1807f5a49
   1807f59e5:	48 8b 8d 70 18 00 00 	mov    rcx,QWORD PTR [rbp+0x1870]
   1807f59ec:	48 8b 49 18          	mov    rcx,QWORD PTR [rcx+0x18]
   1807f59f0:	e8 9b 71 62 00       	call   0x180e1cb90
   1807f59f5:	48 8b cd             	mov    rcx,rbp
   1807f59f8:	48 8b d8             	mov    rbx,rax
   1807f59fb:	e8 d0 a3 df ff       	call   0x1805efdd0
   1807f5a00:	48 8b c8             	mov    rcx,rax
   1807f5a03:	e8 88 71 62 00       	call   0x180e1cb90
   1807f5a08:	f3 0f 10 03          	movss  xmm0,DWORD PTR [rbx]
   1807f5a0c:	f3 0f 10 4b 04       	movss  xmm1,DWORD PTR [rbx+0x4]
   1807f5a11:	f3 0f 5c 00          	subss  xmm0,DWORD PTR [rax]
   1807f5a15:	f3 0f 5c 48 04       	subss  xmm1,DWORD PTR [rax+0x4]
   1807f5a1a:	f3 0f 59 c0          	mulss  xmm0,xmm0
   1807f5a1e:	f3 0f 59 c9          	mulss  xmm1,xmm1
   1807f5a22:	f3 0f 58 c8          	addss  xmm1,xmm0
   1807f5a26:	f3 0f 10 05 6e 19 1e 	movss  xmm0,DWORD PTR [rip+0x21e196e]        # 0x1829d739c
   1807f5a2d:	02 
   1807f5a2e:	f3 0f 11 8c 24 d0 00 	movss  DWORD PTR [rsp+0xd0],xmm1
   1807f5a35:	00 00 
   1807f5a37:	f3 0f 51 f1          	sqrtss xmm6,xmm1
   1807f5a3b:	e8 90 c2 bd ff       	call   0x1803d1cd0
   1807f5a40:	0f 2f c6             	comiss xmm0,xmm6
   1807f5a43:	0f 87 e2 01 00 00    	ja     0x1807f5c2b
   1807f5a49:	48 8b 85 70 18 00 00 	mov    rax,QWORD PTR [rbp+0x1870]
   1807f5a50:	48 8b cd             	mov    rcx,rbp
   1807f5a53:	48 8b b5 68 18 00 00 	mov    rsi,QWORD PTR [rbp+0x1868]
   1807f5a5a:	8b b8 90 49 00 00    	mov    edi,DWORD PTR [rax+0x4990]
   1807f5a60:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
   1807f5a64:	0f b6 98 48 03 00 00 	movzx  ebx,BYTE PTR [rax+0x348]
   1807f5a6b:	e8 20 71 62 00       	call   0x180e1cb90
   1807f5a70:	44 8b cf             	mov    r9d,edi
   1807f5a73:	48 89 74 24 20       	mov    QWORD PTR [rsp+0x20],rsi
   1807f5a78:	44 8b c3             	mov    r8d,ebx
   1807f5a7b:	48 8d 0d 5e 88 f3 02 	lea    rcx,[rip+0x2f3885e]        # 0x18372e2e0
   1807f5a82:	48 8b d0             	mov    rdx,rax
   1807f5a85:	e8 d6 59 42 00       	call   0x180c1b460
   1807f5a8a:	48 8b d8             	mov    rbx,rax
   1807f5a8d:	48 85 c0             	test   rax,rax
   1807f5a90:	0f 84 95 01 00 00    	je     0x1807f5c2b
   1807f5a96:	48 8b c8             	mov    rcx,rax
   1807f5a99:	e8 f2 70 62 00       	call   0x180e1cb90
   1807f5a9e:	f2 0f 10 00          	movsd  xmm0,QWORD PTR [rax]
   1807f5aa2:	f2 0f 11 44 24 40    	movsd  QWORD PTR [rsp+0x40],xmm0
   1807f5aa8:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
   1807f5aab:	89 4c 24 48          	mov    DWORD PTR [rsp+0x48],ecx
   1807f5aaf:	48 8b cd             	mov    rcx,rbp
   1807f5ab2:	e8 d9 70 62 00       	call   0x180e1cb90
   1807f5ab7:	f3 0f 10 15 61 90 09 	movss  xmm2,DWORD PTR [rip+0x3099061]        # 0x18388eb20
   1807f5abe:	03 
   1807f5abf:	48 8d 4c 24 50       	lea    rcx,[rsp+0x50]
   1807f5ac4:	f3 0f 10 1d c4 18 1e 	movss  xmm3,DWORD PTR [rip+0x21e18c4]        # 0x1829d7390
   1807f5acb:	02 
   1807f5acc:	0f 28 ca             	movaps xmm1,xmm2
   1807f5acf:	f3 0f 59 0d 59 18 1e 	mulss  xmm1,DWORD PTR [rip+0x21e1859]        # 0x1829d7330
   1807f5ad6:	02 
   1807f5ad7:	f3 0f 10 40 08       	movss  xmm0,DWORD PTR [rax+0x8]
   1807f5adc:	f3 0f 11 44 24 48    	movss  DWORD PTR [rsp+0x48],xmm0
   1807f5ae2:	f3 0f 58 0d 16 11 31 	addss  xmm1,DWORD PTR [rip+0x2311116]        # 0x182b06c00
   1807f5ae9:	02 
   1807f5aea:	e8 a1 f9 dd ff       	call   0x1805d5490
   1807f5aef:	8b 8d 6c 0b 00 00    	mov    ecx,DWORD PTR [rbp+0xb6c]
   1807f5af5:	4c 8d 84 24 d0 00 00 	lea    r8,[rsp+0xd0]
   1807f5afc:	00 
   1807f5afd:	f3 0f 10 05 6b 86 2c 	movss  xmm0,DWORD PTR [rip+0x22c866b]        # 0x182abe170
   1807f5b04:	02 
   1807f5b05:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   1807f5b0a:	48 89 44 24 30       	mov    QWORD PTR [rsp+0x30],rax
   1807f5b0f:	45 33 c9             	xor    r9d,r9d
   1807f5b12:	89 8c 24 d0 00 00 00 	mov    DWORD PTR [rsp+0xd0],ecx
   1807f5b19:	48 8b 0d d8 42 d5 03 	mov    rcx,QWORD PTR [rip+0x3d542d8]        # 0x184549df8
   1807f5b20:	f3 0f 11 44 24 28    	movss  DWORD PTR [rsp+0x28],xmm0
   1807f5b26:	4c 89 74 24 20       	mov    QWORD PTR [rsp+0x20],r14
   1807f5b2b:	e8 a0 2e eb 01       	call   0x1826a89d0
   1807f5b30:	48 8b 0d 69 cc 46 03 	mov    rcx,QWORD PTR [rip+0x346cc69]        # 0x183c627a0
   1807f5b37:	48 85 c0             	test   rax,rax
   1807f5b3a:	48 8b f8             	mov    rdi,rax
   1807f5b3d:	40 0f 95 c6          	setne  sil
   1807f5b41:	80 79 58 00          	cmp    BYTE PTR [rcx+0x58],0x0
   1807f5b45:	0f 84 da 00 00 00    	je     0x1807f5c25
   1807f5b4b:	48 8b cb             	mov    rcx,rbx
   1807f5b4e:	e8 3d 70 62 00       	call   0x180e1cb90
   1807f5b53:	f3 0f 10 35 25 18 1e 	movss  xmm6,DWORD PTR [rip+0x21e1825]        # 0x1829d7380
   1807f5b5a:	02 
   1807f5b5b:	41 b9 ff 00 00 00    	mov    r9d,0xff
   1807f5b61:	f3 0f 10 0d a7 45 36 	movss  xmm1,DWORD PTR [rip+0x23645a7]        # 0x182b5a110
   1807f5b68:	02 
   1807f5b69:	45 8b c1             	mov    r8d,r9d
   1807f5b6c:	f3 0f 11 74 24 30    	movss  DWORD PTR [rsp+0x30],xmm6
   1807f5b72:	48 8b c8             	mov    rcx,rax
   1807f5b75:	c6 44 24 28 00       	mov    BYTE PTR [rsp+0x28],0x0
   1807f5b7a:	c7 44 24 20 ff 00 00 	mov    DWORD PTR [rsp+0x20],0xff
   1807f5b81:	00 
   1807f5b82:	e8 29 56 5c 01       	call   0x181dbb1b0
   1807f5b87:	48 85 ff             	test   rdi,rdi
   1807f5b8a:	74 59                	je     0x1807f5be5
   1807f5b8c:	48 8b cd             	mov    rcx,rbp
   1807f5b8f:	e8 fc 6f 62 00       	call   0x180e1cb90
   1807f5b94:	f3 0f 11 74 24 38    	movss  DWORD PTR [rsp+0x38],xmm6
   1807f5b9a:	33 ff                	xor    edi,edi
   1807f5b9c:	c6 44 24 30 00       	mov    BYTE PTR [rsp+0x30],0x0
   1807f5ba1:	48 8b c8             	mov    rcx,rax
   1807f5ba4:	c7 44 24 28 ff 00 00 	mov    DWORD PTR [rsp+0x28],0xff
   1807f5bab:	00 
   1807f5bac:	41 b9 ff 00 00 00    	mov    r9d,0xff
   1807f5bb2:	45 33 c0             	xor    r8d,r8d
   1807f5bb5:	89 7c 24 20          	mov    DWORD PTR [rsp+0x20],edi
   1807f5bb9:	49 8b d6             	mov    rdx,r14
   1807f5bbc:	e8 ff 6f 5b 01       	call   0x181dacbc0
   1807f5bc1:	48 8b cb             	mov    rcx,rbx
   1807f5bc4:	e8 c7 6f 62 00       	call   0x180e1cb90
   1807f5bc9:	f3 0f 11 74 24 38    	movss  DWORD PTR [rsp+0x38],xmm6
   1807f5bcf:	48 8b d0             	mov    rdx,rax
   1807f5bd2:	40 88 7c 24 30       	mov    BYTE PTR [rsp+0x30],dil
   1807f5bd7:	41 b9 ff 00 00 00    	mov    r9d,0xff
   1807f5bdd:	45 33 c0             	xor    r8d,r8d
   1807f5be0:	49 8b ce             	mov    rcx,r14
   1807f5be3:	eb 2f                	jmp    0x1807f5c14
   1807f5be5:	48 8b cb             	mov    rcx,rbx
   1807f5be8:	e8 a3 6f 62 00       	call   0x180e1cb90
   1807f5bed:	48 8b cd             	mov    rcx,rbp
   1807f5bf0:	48 8b d8             	mov    rbx,rax
   1807f5bf3:	e8 98 6f 62 00       	call   0x180e1cb90
   1807f5bf8:	33 ff                	xor    edi,edi
   1807f5bfa:	f3 0f 11 74 24 38    	movss  DWORD PTR [rsp+0x38],xmm6
   1807f5c00:	45 33 c9             	xor    r9d,r9d
   1807f5c03:	c6 44 24 30 00       	mov    BYTE PTR [rsp+0x30],0x0
   1807f5c08:	41 b8 ff 00 00 00    	mov    r8d,0xff
   1807f5c0e:	48 8b d3             	mov    rdx,rbx
   1807f5c11:	48 8b c8             	mov    rcx,rax
   1807f5c14:	c7 44 24 28 ff 00 00 	mov    DWORD PTR [rsp+0x28],0xff
   1807f5c1b:	00 
   1807f5c1c:	89 7c 24 20          	mov    DWORD PTR [rsp+0x20],edi
   1807f5c20:	e8 9b 6f 5b 01       	call   0x181dacbc0
   1807f5c25:	40 0f b6 c6          	movzx  eax,sil
   1807f5c29:	eb 02                	jmp    0x1807f5c2d
   1807f5c2b:	32 c0                	xor    al,al
   1807f5c2d:	4c 8d 9c 24 b0 00 00 	lea    r11,[rsp+0xb0]
   1807f5c34:	00 
   1807f5c35:	49 8b 5b 28          	mov    rbx,QWORD PTR [r11+0x28]
   1807f5c39:	49 8b 6b 30          	mov    rbp,QWORD PTR [r11+0x30]
   1807f5c3d:	41 0f 28 73 f0       	movaps xmm6,XMMWORD PTR [r11-0x10]
   1807f5c42:	49 8b e3             	mov    rsp,r11
   1807f5c45:	41 5e                	pop    r14
   1807f5c47:	5f                   	pop    rdi
   1807f5c48:	5e                   	pop    rsi
   1807f5c49:	c3                   	ret
