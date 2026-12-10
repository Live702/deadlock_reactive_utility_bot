
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807e1aa0 <.text+0x7e0aa0>:
   1807e1aa0:	48 89 74 24 20       	mov    QWORD PTR [rsp+0x20],rsi
   1807e1aa5:	57                   	push   rdi
   1807e1aa6:	48 83 ec 30          	sub    rsp,0x30
   1807e1aaa:	48 8b 05 4f 23 04 03 	mov    rax,QWORD PTR [rip+0x304234f]        # 0x183823e00
   1807e1ab1:	48 8b f9             	mov    rdi,rcx
   1807e1ab4:	33 c9                	xor    ecx,ecx
   1807e1ab6:	be ff 00 00 00       	mov    esi,0xff
   1807e1abb:	89 4c 24 48          	mov    DWORD PTR [rsp+0x48],ecx
   1807e1abf:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
   1807e1ac2:	85 d2                	test   edx,edx
   1807e1ac4:	7e 2c                	jle    0x1807e1af2
   1807e1ac6:	e8 15 98 53 01       	call   0x181d1b2e0
   1807e1acb:	48 85 c0             	test   rax,rax
   1807e1ace:	74 1e                	je     0x1807e1aee
   1807e1ad0:	48 8b c8             	mov    rcx,rax
   1807e1ad3:	e8 78 1b 35 00       	call   0x180b33650
   1807e1ad8:	48 85 c0             	test   rax,rax
   1807e1adb:	74 11                	je     0x1807e1aee
   1807e1add:	48 8b d0             	mov    rdx,rax
   1807e1ae0:	48 8d 4c 24 4c       	lea    rcx,[rsp+0x4c]
   1807e1ae5:	e8 b6 23 50 01       	call   0x181ce3ea0
   1807e1aea:	84 c0                	test   al,al
   1807e1aec:	75 2b                	jne    0x1807e1b19
   1807e1aee:	8b 4c 24 48          	mov    ecx,DWORD PTR [rsp+0x48]
   1807e1af2:	4c 8b 05 07 23 04 03 	mov    r8,QWORD PTR [rip+0x3042307]        # 0x183823e00
   1807e1af9:	41 3b 48 10          	cmp    ecx,DWORD PTR [r8+0x10]
   1807e1afd:	74 1a                	je     0x1807e1b19
   1807e1aff:	b8 01 00 00 00       	mov    eax,0x1
   1807e1b04:	0f 4c c6             	cmovl  eax,esi
   1807e1b07:	84 c0                	test   al,al
   1807e1b09:	79 0e                	jns    0x1807e1b19
   1807e1b0b:	ff c1                	inc    ecx
   1807e1b0d:	89 4c 24 48          	mov    DWORD PTR [rsp+0x48],ecx
   1807e1b11:	41 3b 48 10          	cmp    ecx,DWORD PTR [r8+0x10]
   1807e1b15:	7d db                	jge    0x1807e1af2
   1807e1b17:	eb ad                	jmp    0x1807e1ac6
   1807e1b19:	48 8b 0d e0 22 04 03 	mov    rcx,QWORD PTR [rip+0x30422e0]        # 0x183823e00
   1807e1b20:	8b 41 10             	mov    eax,DWORD PTR [rcx+0x10]
   1807e1b23:	89 44 24 50          	mov    DWORD PTR [rsp+0x50],eax
   1807e1b27:	3b 41 10             	cmp    eax,DWORD PTR [rcx+0x10]
   1807e1b2a:	7d 34                	jge    0x1807e1b60
   1807e1b2c:	8b c8                	mov    ecx,eax
   1807e1b2e:	e8 ad 97 53 01       	call   0x181d1b2e0
   1807e1b33:	48 85 c0             	test   rax,rax
   1807e1b36:	74 1e                	je     0x1807e1b56
   1807e1b38:	48 8b c8             	mov    rcx,rax
   1807e1b3b:	e8 10 1b 35 00       	call   0x180b33650
   1807e1b40:	48 85 c0             	test   rax,rax
   1807e1b43:	74 11                	je     0x1807e1b56
   1807e1b45:	48 8b d0             	mov    rdx,rax
   1807e1b48:	48 8d 4c 24 54       	lea    rcx,[rsp+0x54]
   1807e1b4d:	e8 4e 23 50 01       	call   0x181ce3ea0
   1807e1b52:	84 c0                	test   al,al
   1807e1b54:	75 2f                	jne    0x1807e1b85
   1807e1b56:	8b 44 24 50          	mov    eax,DWORD PTR [rsp+0x50]
   1807e1b5a:	66 0f 1f 44 00 00    	nop    WORD PTR [rax+rax*1+0x0]
   1807e1b60:	4c 8b 05 99 22 04 03 	mov    r8,QWORD PTR [rip+0x3042299]        # 0x183823e00
   1807e1b67:	41 3b 40 10          	cmp    eax,DWORD PTR [r8+0x10]
   1807e1b6b:	74 1c                	je     0x1807e1b89
   1807e1b6d:	b9 01 00 00 00       	mov    ecx,0x1
   1807e1b72:	0f 4c ce             	cmovl  ecx,esi
   1807e1b75:	84 c9                	test   cl,cl
   1807e1b77:	79 10                	jns    0x1807e1b89
   1807e1b79:	ff c0                	inc    eax
   1807e1b7b:	89 44 24 50          	mov    DWORD PTR [rsp+0x50],eax
   1807e1b7f:	41 3b 40 10          	cmp    eax,DWORD PTR [r8+0x10]
   1807e1b83:	eb a5                	jmp    0x1807e1b2a
   1807e1b85:	8b 44 24 50          	mov    eax,DWORD PTR [rsp+0x50]
   1807e1b89:	8b 4c 24 48          	mov    ecx,DWORD PTR [rsp+0x48]
   1807e1b8d:	48 89 5c 24 40       	mov    QWORD PTR [rsp+0x40],rbx
   1807e1b92:	3b c8                	cmp    ecx,eax
   1807e1b94:	0f 84 c2 00 00 00    	je     0x1807e1c5c
   1807e1b9a:	e8 41 97 53 01       	call   0x181d1b2e0
   1807e1b9f:	48 85 c0             	test   rax,rax
   1807e1ba2:	74 0d                	je     0x1807e1bb1
   1807e1ba4:	48 8b c8             	mov    rcx,rax
   1807e1ba7:	e8 a4 1a 35 00       	call   0x180b33650
   1807e1bac:	48 8b c8             	mov    rcx,rax
   1807e1baf:	eb 02                	jmp    0x1807e1bb3
   1807e1bb1:	33 c9                	xor    ecx,ecx
   1807e1bb3:	48 8b 5f 18          	mov    rbx,QWORD PTR [rdi+0x18]
   1807e1bb7:	0f b6 83 48 03 00 00 	movzx  eax,BYTE PTR [rbx+0x348]
   1807e1bbe:	38 81 48 03 00 00    	cmp    BYTE PTR [rcx+0x348],al
   1807e1bc4:	74 23                	je     0x1807e1be9
   1807e1bc6:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807e1bc9:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   1807e1bce:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1807e1bd4:	41 b8 05 00 00 00    	mov    r8d,0x5
   1807e1bda:	48 8b d3             	mov    rdx,rbx
   1807e1bdd:	48 8b c8             	mov    rcx,rax
   1807e1be0:	e8 1b 7c 45 00       	call   0x180c39800
   1807e1be5:	84 c0                	test   al,al
   1807e1be7:	75 61                	jne    0x1807e1c4a
   1807e1be9:	8b 4c 24 48          	mov    ecx,DWORD PTR [rsp+0x48]
   1807e1bed:	0f 1f 00             	nop    DWORD PTR [rax]
   1807e1bf0:	4c 8b 05 09 22 04 03 	mov    r8,QWORD PTR [rip+0x3042209]        # 0x183823e00
   1807e1bf7:	41 3b 48 10          	cmp    ecx,DWORD PTR [r8+0x10]
   1807e1bfb:	74 44                	je     0x1807e1c41
   1807e1bfd:	b8 01 00 00 00       	mov    eax,0x1
   1807e1c02:	0f 4c c6             	cmovl  eax,esi
   1807e1c05:	84 c0                	test   al,al
   1807e1c07:	79 38                	jns    0x1807e1c41
   1807e1c09:	ff c1                	inc    ecx
   1807e1c0b:	89 4c 24 48          	mov    DWORD PTR [rsp+0x48],ecx
   1807e1c0f:	41 3b 48 10          	cmp    ecx,DWORD PTR [r8+0x10]
   1807e1c13:	7d db                	jge    0x1807e1bf0
   1807e1c15:	e8 c6 96 53 01       	call   0x181d1b2e0
   1807e1c1a:	48 85 c0             	test   rax,rax
   1807e1c1d:	74 ca                	je     0x1807e1be9
   1807e1c1f:	48 8b c8             	mov    rcx,rax
   1807e1c22:	e8 29 1a 35 00       	call   0x180b33650
   1807e1c27:	48 85 c0             	test   rax,rax
   1807e1c2a:	74 bd                	je     0x1807e1be9
   1807e1c2c:	48 8b d0             	mov    rdx,rax
   1807e1c2f:	48 8d 4c 24 4c       	lea    rcx,[rsp+0x4c]
   1807e1c34:	e8 67 22 50 01       	call   0x181ce3ea0
   1807e1c39:	84 c0                	test   al,al
   1807e1c3b:	74 ac                	je     0x1807e1be9
   1807e1c3d:	8b 4c 24 48          	mov    ecx,DWORD PTR [rsp+0x48]
   1807e1c41:	8b 44 24 50          	mov    eax,DWORD PTR [rsp+0x50]
   1807e1c45:	e9 48 ff ff ff       	jmp    0x1807e1b92
   1807e1c4a:	b0 01                	mov    al,0x1
   1807e1c4c:	48 8b 5c 24 40       	mov    rbx,QWORD PTR [rsp+0x40]
   1807e1c51:	48 8b 74 24 58       	mov    rsi,QWORD PTR [rsp+0x58]
   1807e1c56:	48 83 c4 30          	add    rsp,0x30
   1807e1c5a:	5f                   	pop    rdi
   1807e1c5b:	c3                   	ret
   1807e1c5c:	48 8b 5c 24 40       	mov    rbx,QWORD PTR [rsp+0x40]
   1807e1c61:	32 c0                	xor    al,al
   1807e1c63:	48 8b 74 24 58       	mov    rsi,QWORD PTR [rsp+0x58]
   1807e1c68:	48 83 c4 30          	add    rsp,0x30
   1807e1c6c:	5f                   	pop    rdi
   1807e1c6d:	c3                   	ret
