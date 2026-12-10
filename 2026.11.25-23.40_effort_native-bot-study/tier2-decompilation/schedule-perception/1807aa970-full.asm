
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807aa970 <.text+0x7a9970>:
   1807aa970:	40 53                	rex push rbx
   1807aa972:	48 83 ec 60          	sub    rsp,0x60
   1807aa976:	45 0f bf c8          	movsx  r9d,r8w
   1807aa97a:	48 8b d9             	mov    rbx,rcx
   1807aa97d:	45 85 c9             	test   r9d,r9d
   1807aa980:	74 5b                	je     0x1807aa9dd
   1807aa982:	41 83 f9 01          	cmp    r9d,0x1
   1807aa986:	75 64                	jne    0x1807aa9ec
   1807aa988:	e8 e3 e8 e4 ff       	call   0x1805f9270
   1807aa98d:	84 c0                	test   al,al
   1807aa98f:	74 5b                	je     0x1807aa9ec
   1807aa991:	48 8d 05 28 97 3a 02 	lea    rax,[rip+0x23a9728]        # 0x182b540c0
   1807aa998:	48 c7 44 24 28 85 03 	mov    QWORD PTR [rsp+0x28],0x385
   1807aa99f:	00 00 
   1807aa9a1:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   1807aa9a6:	4c 8d 44 24 40       	lea    r8,[rsp+0x40]
   1807aa9ab:	0f 10 44 24 20       	movups xmm0,XMMWORD PTR [rsp+0x20]
   1807aa9b0:	48 8d 05 e9 98 3a 02 	lea    rax,[rip+0x23a98e9]        # 0x182b542a0
   1807aa9b7:	33 d2                	xor    edx,edx
   1807aa9b9:	48 89 44 24 30       	mov    QWORD PTR [rsp+0x30],rax
   1807aa9be:	48 8b cb             	mov    rcx,rbx
   1807aa9c1:	f2 0f 10 4c 24 30    	movsd  xmm1,QWORD PTR [rsp+0x30]
   1807aa9c7:	f2 0f 11 4c 24 50    	movsd  QWORD PTR [rsp+0x50],xmm1
   1807aa9cd:	0f 29 44 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm0
   1807aa9d2:	e8 b9 b4 e6 ff       	call   0x180615e90
   1807aa9d7:	48 83 c4 60          	add    rsp,0x60
   1807aa9db:	5b                   	pop    rbx
   1807aa9dc:	c3                   	ret
   1807aa9dd:	f3 0f 10 4a 08       	movss  xmm1,DWORD PTR [rdx+0x8]
   1807aa9e2:	48 83 c4 60          	add    rsp,0x60
   1807aa9e6:	5b                   	pop    rbx
   1807aa9e7:	e9 14 97 e6 ff       	jmp    0x180614100
   1807aa9ec:	48 83 c4 60          	add    rsp,0x60
   1807aa9f0:	5b                   	pop    rbx
   1807aa9f1:	c3                   	ret
