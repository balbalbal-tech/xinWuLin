Disassembly of section .text:

000000000049c00e:
  49c00e:	55                   	push   rbp
  49c00f:	48 89 e5             	mov    rbp,rsp
  49c012:	53                   	push   rbx
  49c013:	48 83 ec 48          	sub    rsp,0x48
  49c017:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  49c01b:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  49c01e:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  49c022:	78 0c                	js     49c030
  49c024:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c028:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  49c02b:	3b 45 b4             	cmp    eax,DWORD PTR [rbp-0x4c]
  49c02e:	7f 0a                	jg     49c03a
  49c030:	b8 00 00 00 00       	mov    eax,0x0
  49c035:	e9 40 02 00 00       	jmp    49c27a
  49c03a:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  49c03d:	8d 50 01             	lea    edx,[rax+0x1]
  49c040:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c044:	48 83 c0 18          	add    rax,0x18
  49c048:	89 d6                	mov    esi,edx
  49c04a:	48 89 c7             	mov    rdi,rax
  49c04d:	e8 3c 50 ac 00       	call   f6108e
  49c052:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  49c055:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c059:	89 d6                	mov    esi,edx
  49c05b:	48 89 c7             	mov    rdi,rax
  49c05e:	e8 25 f7 fb ff       	call   45b788
  49c063:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  49c066:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c06a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c06d:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  49c070:	48 98                	cdqe
  49c072:	48 c1 e0 03          	shl    rax,0x3
  49c076:	48 89 c1             	mov    rcx,rax
  49c079:	48 c1 e1 04          	shl    rcx,0x4
  49c07d:	48 01 c8             	add    rax,rcx
  49c080:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49c084:	8b 40 60             	mov    eax,DWORD PTR [rax+0x60]
  49c087:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  49c08a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c08e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c091:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  49c094:	48 98                	cdqe
  49c096:	48 c1 e0 03          	shl    rax,0x3
  49c09a:	48 89 c1             	mov    rcx,rax
  49c09d:	48 c1 e1 04          	shl    rcx,0x4
  49c0a1:	48 01 c8             	add    rax,rcx
  49c0a4:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49c0a8:	8b 40 68             	mov    eax,DWORD PTR [rax+0x68]
  49c0ab:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  49c0ae:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  49c0b1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c0b5:	89 d6                	mov    esi,edx
  49c0b7:	48 89 c7             	mov    rdi,rax
  49c0ba:	e8 93 04 00 00       	call   49c552
  49c0bf:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  49c0c2:	83 f8 04             	cmp    eax,0x4
  49c0c5:	75 18                	jne    49c0df
  49c0c7:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  49c0ca:	85 c0                	test   eax,eax
  49c0cc:	74 11                	je     49c0df
  49c0ce:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  49c0d1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c0d5:	89 d6                	mov    esi,edx
  49c0d7:	48 89 c7             	mov    rdi,rax
  49c0da:	e8 ad 06 00 00       	call   49c78c
  49c0df:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  49c0e2:	85 c0                	test   eax,eax
  49c0e4:	74 10                	je     49c0f6
  49c0e6:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  49c0e9:	83 f8 01             	cmp    eax,0x1
  49c0ec:	74 08                	je     49c0f6
  49c0ee:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  49c0f1:	83 f8 02             	cmp    eax,0x2
  49c0f4:	75 1f                	jne    49c115
  49c0f6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c0fa:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  49c0fe:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  49c101:	ba 00 00 00 00       	mov    edx,0x0
  49c106:	89 ce                	mov    esi,ecx
  49c108:	48 89 c7             	mov    rdi,rax
  49c10b:	e8 68 06 1e 00       	call   67c778
  49c110:	e9 dc 00 00 00       	jmp    49c1f1
  49c115:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  49c118:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c11c:	89 d6                	mov    esi,edx
  49c11e:	48 89 c7             	mov    rdi,rax
  49c121:	e8 ca 09 00 00       	call   49caf0
  49c126:	84 c0                	test   al,al
  49c128:	74 40                	je     49c16a
  49c12a:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  49c131:	bf 00 00 00 00       	mov    edi,0x0
  49c136:	e8 9d f8 fa ff       	call   44b9d8
  49c13b:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  49c13f:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  49c142:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c146:	89 d6                	mov    esi,edx
  49c148:	48 89 c7             	mov    rdi,rax
  49c14b:	e8 38 f6 fb ff       	call   45b788
  49c150:	89 c3                	mov    ebx,eax
  49c152:	e8 c4 68 00 00       	call   4a2a1b
  49c157:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  49c15b:	89 de                	mov    esi,ebx
  49c15d:	48 89 c7             	mov    rdi,rax
  49c160:	e8 cb 27 fc ff       	call   45e930
  49c165:	e9 87 00 00 00       	jmp    49c1f1
  49c16a:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  49c16d:	83 f8 04             	cmp    eax,0x4
  49c170:	75 26                	jne    49c198
  49c172:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c176:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c179:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  49c17c:	48 98                	cdqe
  49c17e:	48 c1 e0 03          	shl    rax,0x3
  49c182:	48 89 c1             	mov    rcx,rax
  49c185:	48 c1 e1 04          	shl    rcx,0x4
  49c189:	48 01 c8             	add    rax,rcx
  49c18c:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49c190:	8b 40 68             	mov    eax,DWORD PTR [rax+0x68]
  49c193:	83 f8 05             	cmp    eax,0x5
  49c196:	74 59                	je     49c1f1
  49c198:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  49c19b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c19f:	89 d6                	mov    esi,edx
  49c1a1:	48 89 c7             	mov    rdi,rax
  49c1a4:	e8 df f5 fb ff       	call   45b788
  49c1a9:	48 63 d0             	movsxd rdx,eax
  49c1ac:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c1b0:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  49c1b4:	b9 00 00 00 00       	mov    ecx,0x0
  49c1b9:	be 04 00 00 00       	mov    esi,0x4
  49c1be:	48 89 c7             	mov    rdi,rax
  49c1c1:	e8 90 93 1d 00       	call   675556
  49c1c6:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  49c1c9:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  49c1cc:	3b 45 b4             	cmp    eax,DWORD PTR [rbp-0x4c]
  49c1cf:	74 06                	je     49c1d7
  49c1d1:	83 7d ec ff          	cmp    DWORD PTR [rbp-0x14],0xffffffff
  49c1d5:	75 1a                	jne    49c1f1
  49c1d7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c1db:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  49c1df:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  49c1e2:	ba 00 00 00 00       	mov    edx,0x0
  49c1e7:	89 ce                	mov    esi,ecx
  49c1e9:	48 89 c7             	mov    rdi,rax
  49c1ec:	e8 2d 90 1d 00       	call   67521e
  49c1f1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c1f5:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c1f8:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  49c1fb:	48 98                	cdqe
  49c1fd:	48 c1 e0 03          	shl    rax,0x3
  49c201:	48 89 c1             	mov    rcx,rax
  49c204:	48 c1 e1 04          	shl    rcx,0x4
  49c208:	48 01 c8             	add    rax,rcx
  49c20b:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49c20f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  49c212:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  49c216:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c21a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c21d:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  49c220:	48 98                	cdqe
  49c222:	48 c1 e0 03          	shl    rax,0x3
  49c226:	48 89 c1             	mov    rcx,rax
  49c229:	48 c1 e1 04          	shl    rcx,0x4
  49c22d:	48 01 c8             	add    rax,rcx
  49c230:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49c234:	48 83 c0 08          	add    rax,0x8
  49c238:	48 89 c7             	mov    rdi,rax
  49c23b:	e8 0e ab 00 00       	call   4a6d4e
  49c240:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c244:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c247:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  49c24a:	48 98                	cdqe
  49c24c:	48 c1 e0 03          	shl    rax,0x3
  49c250:	48 89 c1             	mov    rcx,rax
  49c253:	48 c1 e1 04          	shl    rcx,0x4
  49c257:	48 01 c8             	add    rax,rcx
  49c25a:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49c25e:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  49c265:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  49c268:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  49c26c:	89 d6                	mov    esi,edx
  49c26e:	48 89 c7             	mov    rdi,rax
  49c271:	e8 40 fc ff ff       	call   49beb6
  49c276:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  49c27a:	48 83 c4 48          	add    rsp,0x48
  49c27e:	5b                   	pop    rbx
  49c27f:	c9                   	leave
  49c280:	c3                   	ret
