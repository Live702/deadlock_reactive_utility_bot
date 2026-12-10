
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180836df0 <.text+0x835df0>:
   180836df0:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   180836df5:	48 89 7c 24 18       	mov    QWORD PTR [rsp+0x18],rdi
   180836dfa:	55                   	push   rbp
   180836dfb:	48 8b ec             	mov    rbp,rsp
   180836dfe:	48 83 ec 30          	sub    rsp,0x30
   180836e02:	48 8b da             	mov    rbx,rdx
   180836e05:	e8 26 f6 50 00       	call   0x180d46430
   180836e0a:	4c 8b 0d 27 9c 42 03 	mov    r9,QWORD PTR [rip+0x3429c27]        # 0x183c60a38
   180836e11:	33 ff                	xor    edi,edi
   180836e13:	4d 85 c9             	test   r9,r9
   180836e16:	75 05                	jne    0x180836e1d
   180836e18:	44 8b cf             	mov    r9d,edi
   180836e1b:	eb 04                	jmp    0x180836e21
   180836e1d:	45 8b 49 fc          	mov    r9d,DWORD PTR [r9-0x4]
   180836e21:	48 8d 45 18          	lea    rax,[rbp+0x18]
   180836e25:	48 8b cb             	mov    rcx,rbx
   180836e28:	4c 8d 45 18          	lea    r8,[rbp+0x18]
   180836e2c:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180836e31:	48 8d 15 00 9c 42 03 	lea    rdx,[rip+0x3429c00]        # 0x183c60a38
   180836e38:	e8 33 e9 f8 ff       	call   0x1807c5770
   180836e3d:	40 38 7d 18          	cmp    BYTE PTR [rbp+0x18],dil
   180836e41:	75 22                	jne    0x180836e65
   180836e43:	f7 43 04 ff ff ff 7f 	test   DWORD PTR [rbx+0x4],0x7fffffff
   180836e4a:	48 8b d7             	mov    rdx,rdi
   180836e4d:	74 04                	je     0x180836e53
   180836e4f:	48 8b 53 08          	mov    rdx,QWORD PTR [rbx+0x8]
   180836e53:	48 98                	cdqe
   180836e55:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   180836e59:	48 8d 05 70 3d f7 ff 	lea    rax,[rip+0xfffffffffff73d70]        # 0x1807aabd0
   180836e60:	48 89 44 ca 10       	mov    QWORD PTR [rdx+rcx*8+0x10],rax
   180836e65:	48 8b 05 dc 9b 42 03 	mov    rax,QWORD PTR [rip+0x3429bdc]        # 0x183c60a48
   180836e6c:	44 8b cf             	mov    r9d,edi
   180836e6f:	48 85 c0             	test   rax,rax
   180836e72:	74 04                	je     0x180836e78
   180836e74:	44 8b 48 fc          	mov    r9d,DWORD PTR [rax-0x4]
   180836e78:	48 8d 45 18          	lea    rax,[rbp+0x18]
   180836e7c:	48 8b cb             	mov    rcx,rbx
   180836e7f:	4c 8d 45 18          	lea    r8,[rbp+0x18]
   180836e83:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180836e88:	48 8d 15 b9 9b 42 03 	lea    rdx,[rip+0x3429bb9]        # 0x183c60a48
   180836e8f:	e8 bc ea f8 ff       	call   0x1807c5950
   180836e94:	40 38 7d 18          	cmp    BYTE PTR [rbp+0x18],dil
   180836e98:	75 22                	jne    0x180836ebc
   180836e9a:	f7 43 04 ff ff ff 7f 	test   DWORD PTR [rbx+0x4],0x7fffffff
   180836ea1:	48 8b d7             	mov    rdx,rdi
   180836ea4:	74 04                	je     0x180836eaa
   180836ea6:	48 8b 53 08          	mov    rdx,QWORD PTR [rbx+0x8]
   180836eaa:	48 98                	cdqe
   180836eac:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   180836eb0:	48 8d 05 99 3e f7 ff 	lea    rax,[rip+0xfffffffffff73e99]        # 0x1807aad50
   180836eb7:	48 89 44 ca 10       	mov    QWORD PTR [rdx+rcx*8+0x10],rax
   180836ebc:	48 8b 05 bd 9c 42 03 	mov    rax,QWORD PTR [rip+0x3429cbd]        # 0x183c60b80
   180836ec3:	44 8b cf             	mov    r9d,edi
   180836ec6:	48 85 c0             	test   rax,rax
   180836ec9:	74 04                	je     0x180836ecf
   180836ecb:	44 8b 48 fc          	mov    r9d,DWORD PTR [rax-0x4]
   180836ecf:	48 8d 45 18          	lea    rax,[rbp+0x18]
   180836ed3:	48 8b cb             	mov    rcx,rbx
   180836ed6:	4c 8d 45 18          	lea    r8,[rbp+0x18]
   180836eda:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180836edf:	48 8d 15 9a 9c 42 03 	lea    rdx,[rip+0x3429c9a]        # 0x183c60b80
   180836ee6:	e8 45 ec f8 ff       	call   0x1807c5b30
   180836eeb:	40 38 7d 18          	cmp    BYTE PTR [rbp+0x18],dil
   180836eef:	75 22                	jne    0x180836f13
   180836ef1:	f7 43 04 ff ff ff 7f 	test   DWORD PTR [rbx+0x4],0x7fffffff
   180836ef8:	48 8b d7             	mov    rdx,rdi
   180836efb:	74 04                	je     0x180836f01
   180836efd:	48 8b 53 08          	mov    rdx,QWORD PTR [rbx+0x8]
   180836f01:	48 98                	cdqe
   180836f03:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   180836f07:	48 8d 05 32 3f f7 ff 	lea    rax,[rip+0xfffffffffff73f32]        # 0x1807aae40
   180836f0e:	48 89 44 ca 10       	mov    QWORD PTR [rdx+rcx*8+0x10],rax
   180836f13:	48 8b 05 6e 9c 42 03 	mov    rax,QWORD PTR [rip+0x3429c6e]        # 0x183c60b88
   180836f1a:	44 8b cf             	mov    r9d,edi
   180836f1d:	48 85 c0             	test   rax,rax
   180836f20:	74 04                	je     0x180836f26
   180836f22:	44 8b 48 fc          	mov    r9d,DWORD PTR [rax-0x4]
   180836f26:	48 8d 45 18          	lea    rax,[rbp+0x18]
   180836f2a:	48 8b cb             	mov    rcx,rbx
   180836f2d:	4c 8d 45 18          	lea    r8,[rbp+0x18]
   180836f31:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180836f36:	48 8d 15 4b 9c 42 03 	lea    rdx,[rip+0x3429c4b]        # 0x183c60b88
   180836f3d:	e8 ce ed f8 ff       	call   0x1807c5d10
   180836f42:	40 38 7d 18          	cmp    BYTE PTR [rbp+0x18],dil
   180836f46:	75 22                	jne    0x180836f6a
   180836f48:	f7 43 04 ff ff ff 7f 	test   DWORD PTR [rbx+0x4],0x7fffffff
   180836f4f:	48 8b d7             	mov    rdx,rdi
   180836f52:	74 04                	je     0x180836f58
   180836f54:	48 8b 53 08          	mov    rdx,QWORD PTR [rbx+0x8]
   180836f58:	48 98                	cdqe
   180836f5a:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   180836f5e:	48 8d 05 9b 3f f7 ff 	lea    rax,[rip+0xfffffffffff73f9b]        # 0x1807aaf00
   180836f65:	48 89 44 ca 10       	mov    QWORD PTR [rdx+rcx*8+0x10],rax
   180836f6a:	48 8b 05 1f 9c 42 03 	mov    rax,QWORD PTR [rip+0x3429c1f]        # 0x183c60b90
   180836f71:	44 8b cf             	mov    r9d,edi
   180836f74:	48 85 c0             	test   rax,rax
   180836f77:	74 04                	je     0x180836f7d
   180836f79:	44 8b 48 fc          	mov    r9d,DWORD PTR [rax-0x4]
   180836f7d:	48 8d 45 18          	lea    rax,[rbp+0x18]
   180836f81:	48 8b cb             	mov    rcx,rbx
   180836f84:	4c 8d 45 18          	lea    r8,[rbp+0x18]
   180836f88:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180836f8d:	48 8d 15 fc 9b 42 03 	lea    rdx,[rip+0x3429bfc]        # 0x183c60b90
   180836f94:	e8 57 ef f8 ff       	call   0x1807c5ef0
   180836f99:	40 38 7d 18          	cmp    BYTE PTR [rbp+0x18],dil
   180836f9d:	75 22                	jne    0x180836fc1
   180836f9f:	f7 43 04 ff ff ff 7f 	test   DWORD PTR [rbx+0x4],0x7fffffff
   180836fa6:	48 8b d7             	mov    rdx,rdi
   180836fa9:	74 04                	je     0x180836faf
   180836fab:	48 8b 53 08          	mov    rdx,QWORD PTR [rbx+0x8]
   180836faf:	48 98                	cdqe
   180836fb1:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   180836fb5:	48 8d 05 e4 3f f7 ff 	lea    rax,[rip+0xfffffffffff73fe4]        # 0x1807aafa0
   180836fbc:	48 89 44 ca 10       	mov    QWORD PTR [rdx+rcx*8+0x10],rax
   180836fc1:	48 8b 05 d0 9b 42 03 	mov    rax,QWORD PTR [rip+0x3429bd0]        # 0x183c60b98
   180836fc8:	44 8b cf             	mov    r9d,edi
   180836fcb:	48 85 c0             	test   rax,rax
   180836fce:	74 04                	je     0x180836fd4
   180836fd0:	44 8b 48 fc          	mov    r9d,DWORD PTR [rax-0x4]
   180836fd4:	48 8d 45 18          	lea    rax,[rbp+0x18]
   180836fd8:	48 8b cb             	mov    rcx,rbx
   180836fdb:	4c 8d 45 18          	lea    r8,[rbp+0x18]
   180836fdf:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180836fe4:	48 8d 15 ad 9b 42 03 	lea    rdx,[rip+0x3429bad]        # 0x183c60b98
   180836feb:	e8 e0 f0 f8 ff       	call   0x1807c60d0
   180836ff0:	40 38 7d 18          	cmp    BYTE PTR [rbp+0x18],dil
   180836ff4:	75 22                	jne    0x180837018
   180836ff6:	f7 43 04 ff ff ff 7f 	test   DWORD PTR [rbx+0x4],0x7fffffff
   180836ffd:	48 8b d7             	mov    rdx,rdi
   180837000:	74 04                	je     0x180837006
   180837002:	48 8b 53 08          	mov    rdx,QWORD PTR [rbx+0x8]
   180837006:	48 98                	cdqe
   180837008:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   18083700c:	48 8d 05 5d 40 f7 ff 	lea    rax,[rip+0xfffffffffff7405d]        # 0x1807ab070
   180837013:	48 89 44 ca 10       	mov    QWORD PTR [rdx+rcx*8+0x10],rax
   180837018:	48 8b 05 81 9b 42 03 	mov    rax,QWORD PTR [rip+0x3429b81]        # 0x183c60ba0
   18083701f:	44 8b cf             	mov    r9d,edi
   180837022:	48 85 c0             	test   rax,rax
   180837025:	74 04                	je     0x18083702b
   180837027:	44 8b 48 fc          	mov    r9d,DWORD PTR [rax-0x4]
   18083702b:	48 8d 45 18          	lea    rax,[rbp+0x18]
   18083702f:	48 8b cb             	mov    rcx,rbx
   180837032:	4c 8d 45 18          	lea    r8,[rbp+0x18]
   180837036:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   18083703b:	48 8d 15 5e 9b 42 03 	lea    rdx,[rip+0x3429b5e]        # 0x183c60ba0
   180837042:	e8 69 f2 f8 ff       	call   0x1807c62b0
   180837047:	40 38 7d 18          	cmp    BYTE PTR [rbp+0x18],dil
   18083704b:	75 22                	jne    0x18083706f
   18083704d:	f7 43 04 ff ff ff 7f 	test   DWORD PTR [rbx+0x4],0x7fffffff
   180837054:	48 8b d7             	mov    rdx,rdi
   180837057:	74 04                	je     0x18083705d
   180837059:	48 8b 53 08          	mov    rdx,QWORD PTR [rbx+0x8]
   18083705d:	48 98                	cdqe
   18083705f:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   180837063:	48 8d 05 96 40 f7 ff 	lea    rax,[rip+0xfffffffffff74096]        # 0x1807ab100
   18083706a:	48 89 44 ca 10       	mov    QWORD PTR [rdx+rcx*8+0x10],rax
   18083706f:	48 8b 05 32 9b 42 03 	mov    rax,QWORD PTR [rip+0x3429b32]        # 0x183c60ba8
   180837076:	44 8b cf             	mov    r9d,edi
   180837079:	48 85 c0             	test   rax,rax
   18083707c:	74 04                	je     0x180837082
   18083707e:	44 8b 48 fc          	mov    r9d,DWORD PTR [rax-0x4]
   180837082:	48 8d 45 18          	lea    rax,[rbp+0x18]
   180837086:	48 8b cb             	mov    rcx,rbx
   180837089:	4c 8d 45 18          	lea    r8,[rbp+0x18]
   18083708d:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180837092:	48 8d 15 0f 9b 42 03 	lea    rdx,[rip+0x3429b0f]        # 0x183c60ba8
   180837099:	e8 f2 f3 f8 ff       	call   0x1807c6490
   18083709e:	40 38 7d 18          	cmp    BYTE PTR [rbp+0x18],dil
   1808370a2:	75 22                	jne    0x1808370c6
   1808370a4:	f7 43 04 ff ff ff 7f 	test   DWORD PTR [rbx+0x4],0x7fffffff
   1808370ab:	48 8b d7             	mov    rdx,rdi
   1808370ae:	74 04                	je     0x1808370b4
   1808370b0:	48 8b 53 08          	mov    rdx,QWORD PTR [rbx+0x8]
   1808370b4:	48 98                	cdqe
   1808370b6:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   1808370ba:	48 8d 05 4f 40 f7 ff 	lea    rax,[rip+0xfffffffffff7404f]        # 0x1807ab110
   1808370c1:	48 89 44 ca 10       	mov    QWORD PTR [rdx+rcx*8+0x10],rax
   1808370c6:	48 8b 05 e3 9a 42 03 	mov    rax,QWORD PTR [rip+0x3429ae3]        # 0x183c60bb0
   1808370cd:	44 8b cf             	mov    r9d,edi
   1808370d0:	48 85 c0             	test   rax,rax
   1808370d3:	74 04                	je     0x1808370d9
   1808370d5:	44 8b 48 fc          	mov    r9d,DWORD PTR [rax-0x4]
   1808370d9:	48 8d 45 18          	lea    rax,[rbp+0x18]
   1808370dd:	48 8b cb             	mov    rcx,rbx
   1808370e0:	4c 8d 45 18          	lea    r8,[rbp+0x18]
   1808370e4:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   1808370e9:	48 8d 15 c0 9a 42 03 	lea    rdx,[rip+0x3429ac0]        # 0x183c60bb0
   1808370f0:	e8 7b f5 f8 ff       	call   0x1807c6670
   1808370f5:	40 38 7d 18          	cmp    BYTE PTR [rbp+0x18],dil
   1808370f9:	75 22                	jne    0x18083711d
   1808370fb:	f7 43 04 ff ff ff 7f 	test   DWORD PTR [rbx+0x4],0x7fffffff
   180837102:	48 8b d7             	mov    rdx,rdi
   180837105:	74 04                	je     0x18083710b
   180837107:	48 8b 53 08          	mov    rdx,QWORD PTR [rbx+0x8]
   18083710b:	48 98                	cdqe
   18083710d:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   180837111:	48 8d 05 08 40 f7 ff 	lea    rax,[rip+0xfffffffffff74008]        # 0x1807ab120
   180837118:	48 89 44 ca 10       	mov    QWORD PTR [rdx+rcx*8+0x10],rax
   18083711d:	48 8b 05 94 9a 42 03 	mov    rax,QWORD PTR [rip+0x3429a94]        # 0x183c60bb8
   180837124:	44 8b cf             	mov    r9d,edi
   180837127:	48 85 c0             	test   rax,rax
   18083712a:	74 04                	je     0x180837130
   18083712c:	44 8b 48 fc          	mov    r9d,DWORD PTR [rax-0x4]
   180837130:	48 8d 45 18          	lea    rax,[rbp+0x18]
   180837134:	48 8b cb             	mov    rcx,rbx
   180837137:	4c 8d 45 18          	lea    r8,[rbp+0x18]
   18083713b:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180837140:	48 8d 15 71 9a 42 03 	lea    rdx,[rip+0x3429a71]        # 0x183c60bb8
   180837147:	e8 c4 dc f8 ff       	call   0x1807c4e10
   18083714c:	40 38 7d 18          	cmp    BYTE PTR [rbp+0x18],dil
   180837150:	75 22                	jne    0x180837174
   180837152:	f7 43 04 ff ff ff 7f 	test   DWORD PTR [rbx+0x4],0x7fffffff
   180837159:	48 8b d7             	mov    rdx,rdi
   18083715c:	74 04                	je     0x180837162
   18083715e:	48 8b 53 08          	mov    rdx,QWORD PTR [rbx+0x8]
   180837162:	48 98                	cdqe
   180837164:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   180837168:	48 8d 05 01 38 f7 ff 	lea    rax,[rip+0xfffffffffff73801]        # 0x1807aa970
   18083716f:	48 89 44 ca 10       	mov    QWORD PTR [rdx+rcx*8+0x10],rax
   180837174:	48 8b 05 45 9a 42 03 	mov    rax,QWORD PTR [rip+0x3429a45]        # 0x183c60bc0
   18083717b:	44 8b cf             	mov    r9d,edi
   18083717e:	48 85 c0             	test   rax,rax
   180837181:	74 04                	je     0x180837187
   180837183:	44 8b 48 fc          	mov    r9d,DWORD PTR [rax-0x4]
   180837187:	48 8d 45 18          	lea    rax,[rbp+0x18]
   18083718b:	48 8b cb             	mov    rcx,rbx
   18083718e:	4c 8d 45 18          	lea    r8,[rbp+0x18]
   180837192:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180837197:	48 8d 15 22 9a 42 03 	lea    rdx,[rip+0x3429a22]        # 0x183c60bc0
   18083719e:	e8 4d de f8 ff       	call   0x1807c4ff0
   1808371a3:	40 38 7d 18          	cmp    BYTE PTR [rbp+0x18],dil
   1808371a7:	75 22                	jne    0x1808371cb
   1808371a9:	f7 43 04 ff ff ff 7f 	test   DWORD PTR [rbx+0x4],0x7fffffff
   1808371b0:	48 8b d7             	mov    rdx,rdi
   1808371b3:	74 04                	je     0x1808371b9
   1808371b5:	48 8b 53 08          	mov    rdx,QWORD PTR [rbx+0x8]
   1808371b9:	48 98                	cdqe
   1808371bb:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   1808371bf:	48 8d 05 3a 38 f7 ff 	lea    rax,[rip+0xfffffffffff7383a]        # 0x1807aaa00
   1808371c6:	48 89 44 ca 10       	mov    QWORD PTR [rdx+rcx*8+0x10],rax
   1808371cb:	48 8b 05 f6 99 42 03 	mov    rax,QWORD PTR [rip+0x34299f6]        # 0x183c60bc8
   1808371d2:	44 8b cf             	mov    r9d,edi
   1808371d5:	48 85 c0             	test   rax,rax
   1808371d8:	74 04                	je     0x1808371de
   1808371da:	44 8b 48 fc          	mov    r9d,DWORD PTR [rax-0x4]
   1808371de:	48 8d 45 18          	lea    rax,[rbp+0x18]
   1808371e2:	48 8b cb             	mov    rcx,rbx
   1808371e5:	4c 8d 45 18          	lea    r8,[rbp+0x18]
   1808371e9:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   1808371ee:	48 8d 15 d3 99 42 03 	lea    rdx,[rip+0x34299d3]        # 0x183c60bc8
   1808371f5:	e8 d6 df f8 ff       	call   0x1807c51d0
   1808371fa:	40 38 7d 18          	cmp    BYTE PTR [rbp+0x18],dil
   1808371fe:	75 22                	jne    0x180837222
   180837200:	f7 43 04 ff ff ff 7f 	test   DWORD PTR [rbx+0x4],0x7fffffff
   180837207:	48 8b d7             	mov    rdx,rdi
   18083720a:	74 04                	je     0x180837210
   18083720c:	48 8b 53 08          	mov    rdx,QWORD PTR [rbx+0x8]
   180837210:	48 98                	cdqe
   180837212:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   180837216:	48 8d 05 03 39 f7 ff 	lea    rax,[rip+0xfffffffffff73903]        # 0x1807aab20
   18083721d:	48 89 44 ca 10       	mov    QWORD PTR [rdx+rcx*8+0x10],rax
   180837222:	48 8b 05 a7 99 42 03 	mov    rax,QWORD PTR [rip+0x34299a7]        # 0x183c60bd0
   180837229:	44 8b cf             	mov    r9d,edi
   18083722c:	48 85 c0             	test   rax,rax
   18083722f:	74 04                	je     0x180837235
   180837231:	44 8b 48 fc          	mov    r9d,DWORD PTR [rax-0x4]
   180837235:	48 8d 45 18          	lea    rax,[rbp+0x18]
   180837239:	48 8b cb             	mov    rcx,rbx
   18083723c:	4c 8d 45 18          	lea    r8,[rbp+0x18]
   180837240:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180837245:	48 8d 15 84 99 42 03 	lea    rdx,[rip+0x3429984]        # 0x183c60bd0
   18083724c:	e8 5f e1 f8 ff       	call   0x1807c53b0
   180837251:	40 38 7d 18          	cmp    BYTE PTR [rbp+0x18],dil
   180837255:	75 22                	jne    0x180837279
   180837257:	f7 43 04 ff ff ff 7f 	test   DWORD PTR [rbx+0x4],0x7fffffff
   18083725e:	48 8b d7             	mov    rdx,rdi
   180837261:	74 04                	je     0x180837267
   180837263:	48 8b 53 08          	mov    rdx,QWORD PTR [rbx+0x8]
   180837267:	48 98                	cdqe
   180837269:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   18083726d:	48 8d 05 bc 38 f7 ff 	lea    rax,[rip+0xfffffffffff738bc]        # 0x1807aab30
   180837274:	48 89 44 ca 10       	mov    QWORD PTR [rdx+rcx*8+0x10],rax
   180837279:	48 8b 05 60 99 42 03 	mov    rax,QWORD PTR [rip+0x3429960]        # 0x183c60be0
   180837280:	44 8b cf             	mov    r9d,edi
   180837283:	48 85 c0             	test   rax,rax
   180837286:	74 04                	je     0x18083728c
   180837288:	44 8b 48 fc          	mov    r9d,DWORD PTR [rax-0x4]
   18083728c:	48 8d 45 18          	lea    rax,[rbp+0x18]
   180837290:	48 8b cb             	mov    rcx,rbx
   180837293:	4c 8d 45 18          	lea    r8,[rbp+0x18]
   180837297:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   18083729c:	48 8d 15 3d 99 42 03 	lea    rdx,[rip+0x342993d]        # 0x183c60be0
   1808372a3:	e8 e8 e2 f8 ff       	call   0x1807c5590
   1808372a8:	40 38 7d 18          	cmp    BYTE PTR [rbp+0x18],dil
   1808372ac:	75 1f                	jne    0x1808372cd
   1808372ae:	f7 43 04 ff ff ff 7f 	test   DWORD PTR [rbx+0x4],0x7fffffff
   1808372b5:	74 04                	je     0x1808372bb
   1808372b7:	48 8b 7b 08          	mov    rdi,QWORD PTR [rbx+0x8]
   1808372bb:	48 98                	cdqe
   1808372bd:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   1808372c1:	48 8d 05 78 38 f7 ff 	lea    rax,[rip+0xfffffffffff73878]        # 0x1807aab40
   1808372c8:	48 89 44 cf 10       	mov    QWORD PTR [rdi+rcx*8+0x10],rax
   1808372cd:	48 8b 5c 24 40       	mov    rbx,QWORD PTR [rsp+0x40]
   1808372d2:	48 8b 7c 24 50       	mov    rdi,QWORD PTR [rsp+0x50]
   1808372d7:	48 83 c4 30          	add    rsp,0x30
   1808372db:	5d                   	pop    rbp
   1808372dc:	c3                   	ret
