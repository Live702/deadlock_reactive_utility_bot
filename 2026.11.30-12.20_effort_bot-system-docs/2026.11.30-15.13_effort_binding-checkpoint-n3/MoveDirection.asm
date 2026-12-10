
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082ab70 <.text+0x829b70>:
   18082ab70:	48 89 5c 24 20       	mov    QWORD PTR [rsp+0x20],rbx
   18082ab75:	55                   	push   rbp
   18082ab76:	41 56                	push   r14
   18082ab78:	41 57                	push   r15
   18082ab7a:	48 83 ec 50          	sub    rsp,0x50
   18082ab7e:	48 8b ea             	mov    rbp,rdx
   18082ab81:	4c 8b f1             	mov    r14,rcx
   18082ab84:	48 8d 54 24 70       	lea    rdx,[rsp+0x70]
   18082ab89:	48 81 c1 08 0e 00 00 	add    rcx,0xe08
   18082ab90:	e8 4b 85 ec ff       	call   0x1806f30e0
   18082ab95:	48 8b 05 9c ed 46 03 	mov    rax,QWORD PTR [rip+0x346ed9c]        # 0x183c99938
   18082ab9c:	48 39 44 24 70       	cmp    QWORD PTR [rsp+0x70],rax
   18082aba1:	0f 85 cc 00 00 00    	jne    0x18082ac73
   18082aba7:	49 8b 86 70 18 00 00 	mov    rax,QWORD PTR [r14+0x1870]
   18082abae:	49 8b ce             	mov    rcx,r14
   18082abb1:	48 89 74 24 78       	mov    QWORD PTR [rsp+0x78],rsi
   18082abb6:	49 8b b6 68 18 00 00 	mov    rsi,QWORD PTR [r14+0x1868]
   18082abbd:	48 89 bc 24 80 00 00 	mov    QWORD PTR [rsp+0x80],rdi
   18082abc4:	00 
   18082abc5:	8b b8 90 49 00 00    	mov    edi,DWORD PTR [rax+0x4990]
   18082abcb:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
   18082abcf:	0f b6 98 48 03 00 00 	movzx  ebx,BYTE PTR [rax+0x348]
   18082abd6:	e8 b5 e8 60 00       	call   0x180e39490
   18082abdb:	44 8b cf             	mov    r9d,edi
   18082abde:	48 89 74 24 20       	mov    QWORD PTR [rsp+0x20],rsi
   18082abe3:	44 8b c3             	mov    r8d,ebx
   18082abe6:	48 8d 0d e3 69 f3 02 	lea    rcx,[rip+0x2f369e3]        # 0x1837615d0
   18082abed:	48 8b d0             	mov    rdx,rax
   18082abf0:	e8 bb 45 41 00       	call   0x180c3f1b0
   18082abf5:	48 8b bc 24 80 00 00 	mov    rdi,QWORD PTR [rsp+0x80]
   18082abfc:	00 
   18082abfd:	48 8b d8             	mov    rbx,rax
   18082ac00:	48 8b 74 24 78       	mov    rsi,QWORD PTR [rsp+0x78]
   18082ac05:	48 85 c0             	test   rax,rax
   18082ac08:	74 69                	je     0x18082ac73
   18082ac0a:	41 80 be 20 17 00 00 	cmp    BYTE PTR [r14+0x1720],0x0
   18082ac11:	00 
   18082ac12:	41 0f b6 86 48 03 00 	movzx  eax,BYTE PTR [r14+0x348]
   18082ac19:	00 
   18082ac1a:	75 07                	jne    0x18082ac23
   18082ac1c:	8b c8                	mov    ecx,eax
   18082ac1e:	e8 3d fb 42 00       	call   0x180c5a760
   18082ac23:	8b d0                	mov    edx,eax
   18082ac25:	48 8b cb             	mov    rcx,rbx
   18082ac28:	e8 f3 6a 41 00       	call   0x180c41720
   18082ac2d:	48 85 c0             	test   rax,rax
   18082ac30:	74 41                	je     0x18082ac73
   18082ac32:	48 8b c8             	mov    rcx,rax
   18082ac35:	e8 56 e8 60 00       	call   0x180e39490
   18082ac3a:	48 8b d8             	mov    rbx,rax
   18082ac3d:	49 8b ce             	mov    rcx,r14
   18082ac40:	e8 4b e8 60 00       	call   0x180e39490
   18082ac45:	f3 0f 10 03          	movss  xmm0,DWORD PTR [rbx]
   18082ac49:	f3 0f 10 4b 04       	movss  xmm1,DWORD PTR [rbx+0x4]
   18082ac4e:	f3 0f 10 53 08       	movss  xmm2,DWORD PTR [rbx+0x8]
   18082ac53:	f3 0f 5c 00          	subss  xmm0,DWORD PTR [rax]
   18082ac57:	f3 0f 5c 48 04       	subss  xmm1,DWORD PTR [rax+0x4]
   18082ac5c:	f3 0f 5c 50 08       	subss  xmm2,DWORD PTR [rax+0x8]
   18082ac61:	0f 14 c1             	unpcklps xmm0,xmm1
   18082ac64:	f2 0f 11 45 00       	movsd  QWORD PTR [rbp+0x0],xmm0
   18082ac69:	f3 0f 11 55 08       	movss  DWORD PTR [rbp+0x8],xmm2
   18082ac6e:	e9 66 01 00 00       	jmp    0x18082add9
   18082ac73:	48 8d 54 24 70       	lea    rdx,[rsp+0x70]
   18082ac78:	49 8d 8e 08 0e 00 00 	lea    rcx,[r14+0xe08]
   18082ac7f:	e8 5c 84 ec ff       	call   0x1806f30e0
   18082ac84:	48 8b 05 8d ec 46 03 	mov    rax,QWORD PTR [rip+0x346ec8d]        # 0x183c99918
   18082ac8b:	48 39 44 24 70       	cmp    QWORD PTR [rsp+0x70],rax
   18082ac90:	74 3d                	je     0x18082accf
   18082ac92:	49 8b 9e f8 0e 00 00 	mov    rbx,QWORD PTR [r14+0xef8]
   18082ac99:	33 d2                	xor    edx,edx
   18082ac9b:	48 8b cb             	mov    rcx,rbx
   18082ac9e:	e8 3d 68 e2 ff       	call   0x1806514e0
   18082aca3:	85 c0                	test   eax,eax
   18082aca5:	79 04                	jns    0x18082acab
   18082aca7:	33 c0                	xor    eax,eax
   18082aca9:	eb 0f                	jmp    0x18082acba
   18082acab:	48 63 c8             	movsxd rcx,eax
   18082acae:	48 8b 43 70          	mov    rax,QWORD PTR [rbx+0x70]
   18082acb2:	48 c1 e1 05          	shl    rcx,0x5
   18082acb6:	48 8b 04 01          	mov    rax,QWORD PTR [rcx+rax*1]
   18082acba:	f2 0f 10 40 20       	movsd  xmm0,QWORD PTR [rax+0x20]
   18082acbf:	f2 0f 11 45 00       	movsd  QWORD PTR [rbp+0x0],xmm0
   18082acc4:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
   18082acc7:	89 45 08             	mov    DWORD PTR [rbp+0x8],eax
   18082acca:	e9 12 01 00 00       	jmp    0x18082ade1
   18082accf:	49 8b 8e 68 18 00 00 	mov    rcx,QWORD PTR [r14+0x1868]
   18082acd6:	48 8d 54 24 30       	lea    rdx,[rsp+0x30]
   18082acdb:	e8 10 e8 60 00       	call   0x180e394f0
   18082ace0:	0f 57 c0             	xorps  xmm0,xmm0
   18082ace3:	0f 2e 44 24 30       	ucomiss xmm0,DWORD PTR [rsp+0x30]
   18082ace8:	0f 8a d9 00 00 00    	jp     0x18082adc7
   18082acee:	0f 85 d3 00 00 00    	jne    0x18082adc7
   18082acf4:	0f 2e 44 24 34       	ucomiss xmm0,DWORD PTR [rsp+0x34]
   18082acf9:	0f 8a c8 00 00 00    	jp     0x18082adc7
   18082acff:	0f 85 c2 00 00 00    	jne    0x18082adc7
   18082ad05:	0f 2e 44 24 38       	ucomiss xmm0,DWORD PTR [rsp+0x38]
   18082ad0a:	0f 8a b7 00 00 00    	jp     0x18082adc7
   18082ad10:	0f 85 b1 00 00 00    	jne    0x18082adc7
   18082ad16:	49 8b ce             	mov    rcx,r14
   18082ad19:	e8 e2 b2 dc ff       	call   0x1805f6000
   18082ad1e:	48 85 c0             	test   rax,rax
   18082ad21:	74 1b                	je     0x18082ad3e
   18082ad23:	49 8b ce             	mov    rcx,r14
   18082ad26:	e8 65 e7 60 00       	call   0x180e39490
   18082ad2b:	49 8b ce             	mov    rcx,r14
   18082ad2e:	48 8b d8             	mov    rbx,rax
   18082ad31:	e8 ca b2 dc ff       	call   0x1805f6000
   18082ad36:	48 8b c8             	mov    rcx,rax
   18082ad39:	e9 02 ff ff ff       	jmp    0x18082ac40
   18082ad3e:	49 8b 8e 68 18 00 00 	mov    rcx,QWORD PTR [r14+0x1868]
   18082ad45:	0f 29 74 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm6
   18082ad4a:	e8 f1 d8 60 00       	call   0x180e38640
   18082ad4f:	0f 28 0d 7a d2 cc 03 	movaps xmm1,XMMWORD PTR [rip+0x3ccd27a]        # 0x1844f7fd0
   18082ad56:	0f 28 e1             	movaps xmm4,xmm1
   18082ad59:	0f 28 c1             	movaps xmm0,xmm1
   18082ad5c:	0f c6 e1 12          	shufps xmm4,xmm1,0x12
   18082ad60:	0f 10 70 10          	movups xmm6,XMMWORD PTR [rax+0x10]
   18082ad64:	0f 28 ee             	movaps xmm5,xmm6
   18082ad67:	0f c6 c1 09          	shufps xmm0,xmm1,0x9
   18082ad6b:	0f c6 ee 09          	shufps xmm5,xmm6,0x9
   18082ad6f:	0f 28 de             	movaps xmm3,xmm6
   18082ad72:	0f c6 de 12          	shufps xmm3,xmm6,0x12
   18082ad76:	0f 59 e5             	mulps  xmm4,xmm5
   18082ad79:	0f 59 c3             	mulps  xmm0,xmm3
   18082ad7c:	0f c6 f6 ff          	shufps xmm6,xmm6,0xff
   18082ad80:	0f 5c e0             	subps  xmm4,xmm0
   18082ad83:	0f 58 e4             	addps  xmm4,xmm4
   18082ad86:	0f 59 f4             	mulps  xmm6,xmm4
   18082ad89:	0f 28 d4             	movaps xmm2,xmm4
   18082ad8c:	0f c6 d4 12          	shufps xmm2,xmm4,0x12
   18082ad90:	0f 59 d5             	mulps  xmm2,xmm5
   18082ad93:	0f 58 f1             	addps  xmm6,xmm1
   18082ad96:	0f c6 e4 09          	shufps xmm4,xmm4,0x9
   18082ad9a:	0f 59 e3             	mulps  xmm4,xmm3
   18082ad9d:	0f 5c d4             	subps  xmm2,xmm4
   18082ada0:	0f 58 d6             	addps  xmm2,xmm6
   18082ada3:	0f 28 74 24 40       	movaps xmm6,XMMWORD PTR [rsp+0x40]
   18082ada8:	0f 28 ca             	movaps xmm1,xmm2
   18082adab:	f3 0f 11 55 00       	movss  DWORD PTR [rbp+0x0],xmm2
   18082adb0:	0f 28 c2             	movaps xmm0,xmm2
   18082adb3:	0f c6 ca aa          	shufps xmm1,xmm2,0xaa
   18082adb7:	0f c6 c2 55          	shufps xmm0,xmm2,0x55
   18082adbb:	f3 0f 11 45 04       	movss  DWORD PTR [rbp+0x4],xmm0
   18082adc0:	f3 0f 11 4d 08       	movss  DWORD PTR [rbp+0x8],xmm1
   18082adc5:	eb 1a                	jmp    0x18082ade1
   18082adc7:	f2 0f 10 44 24 30    	movsd  xmm0,QWORD PTR [rsp+0x30]
   18082adcd:	8b 44 24 38          	mov    eax,DWORD PTR [rsp+0x38]
   18082add1:	f2 0f 11 45 00       	movsd  QWORD PTR [rbp+0x0],xmm0
   18082add6:	89 45 08             	mov    DWORD PTR [rbp+0x8],eax
   18082add9:	48 8b cd             	mov    rcx,rbp
   18082addc:	e8 5f 24 a2 ff       	call   0x18024d240
   18082ade1:	48 8b 9c 24 88 00 00 	mov    rbx,QWORD PTR [rsp+0x88]
   18082ade8:	00 
   18082ade9:	48 8b c5             	mov    rax,rbp
   18082adec:	48 83 c4 50          	add    rsp,0x50
   18082adf0:	41 5f                	pop    r15
   18082adf2:	41 5e                	pop    r14
   18082adf4:	5d                   	pop    rbp
   18082adf5:	c3                   	ret
