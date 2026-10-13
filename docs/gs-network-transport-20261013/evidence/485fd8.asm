Disassembly of section .text:

0000000000485fd8:
  485fd8:	55                   	push   rbp
  485fd9:	48 89 e5             	mov    rbp,rsp
  485fdc:	41 54                	push   r12
  485fde:	53                   	push   rbx
  485fdf:	48 83 ec 50          	sub    rsp,0x50
  485fe3:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  485fe7:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  485fea:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  485fee:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  485ff1:	89 d6                	mov    esi,edx
  485ff3:	48 89 c7             	mov    rdi,rax
  485ff6:	e8 ef 54 01 00       	call   49b4ea
  485ffb:	85 c0                	test   eax,eax
  485ffd:	0f 94 c0             	sete   al
  486000:	84 c0                	test   al,al
  486002:	74 0a                	je     48600e
  486004:	bb 00 00 00 00       	mov    ebx,0x0
  486009:	e9 d8 02 00 00       	jmp    4862e6
  48600e:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  486011:	8d 50 08             	lea    edx,[rax+0x8]
  486014:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  486018:	89 90 00 01 00 00    	mov    DWORD PTR [rax+0x100],edx
  48601e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  486022:	8b 80 00 01 00 00    	mov    eax,DWORD PTR [rax+0x100]
  486028:	48 98                	cdqe
  48602a:	48 c1 e0 04          	shl    rax,0x4
  48602e:	48 89 c7             	mov    rdi,rax
  486031:	e8 ca ef ec 00       	call   1355000
  486036:	48 89 c2             	mov    rdx,rax
  486039:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48603d:	48 89 90 f8 00 00 00 	mov    QWORD PTR [rax+0xf8],rdx
  486044:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  486048:	48 8b 80 f8 00 00 00 	mov    rax,QWORD PTR [rax+0xf8]
  48604f:	48 85 c0             	test   rax,rax
  486052:	75 18                	jne    48606c
  486054:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  486058:	c7 80 00 01 00 00 00 	mov    DWORD PTR [rax+0x100],0x0
  48605f:	00 00 00 
  486062:	bb 00 00 00 00       	mov    ebx,0x0
  486067:	e9 7a 02 00 00       	jmp    4862e6
  48606c:	8b 05 a6 f8 ad 01    	mov    eax,DWORD PTR [rip+0x1adf8a6]        # 1f65918
  486072:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  486076:	48 8d 9a b0 00 00 00 	lea    rbx,[rdx+0xb0]
  48607d:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  486084:	00 00 
  486086:	c7 44 24 08 02 00 00 	mov    DWORD PTR [rsp+0x8],0x2
  48608d:	00 
  48608e:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  486095:	41 b9 00 00 10 00    	mov    r9d,0x100000
  48609b:	41 b8 00 20 00 00    	mov    r8d,0x2000
  4860a1:	b9 08 00 00 00       	mov    ecx,0x8
  4860a6:	89 c2                	mov    edx,eax
  4860a8:	be a0 f0 e8 01       	mov    esi,0x1e8f0a0
  4860ad:	48 89 df             	mov    rdi,rbx
  4860b0:	e8 43 52 02 00       	call   4ab2f8
  4860b5:	85 c0                	test   eax,eax
  4860b7:	0f 94 c0             	sete   al
  4860ba:	84 c0                	test   al,al
  4860bc:	74 0a                	je     4860c8
  4860be:	bb 00 00 00 00       	mov    ebx,0x0
  4860c3:	e9 1e 02 00 00       	jmp    4862e6
  4860c8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4860cc:	48 83 c0 28          	add    rax,0x28
  4860d0:	ba 88 00 00 00       	mov    edx,0x88
  4860d5:	be 00 00 00 00       	mov    esi,0x0
  4860da:	48 89 c7             	mov    rdi,rax
  4860dd:	e8 86 51 fc ff       	call   44b268
  4860e2:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4860e6:	48 89 c7             	mov    rdi,rax
  4860e9:	e8 e4 57 fd ff       	call   45b8d2
  4860ee:	ba 00 00 00 00       	mov    edx,0x0
  4860f3:	be 00 00 00 00       	mov    esi,0x0
  4860f8:	bf 60 ad 35 01       	mov    edi,0x135ad60
  4860fd:	e8 26 0a ad 00       	call   f56b28
  486102:	48 89 c2             	mov    rdx,rax
  486105:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  486109:	48 89 d6             	mov    rsi,rdx
  48610c:	48 89 c7             	mov    rdi,rax
  48610f:	e8 ee 57 fd ff       	call   45b902
  486114:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  486118:	48 89 c7             	mov    rdi,rax
  48611b:	e8 12 58 fd ff       	call   45b932
  486120:	84 c0                	test   al,al
  486122:	0f 84 8c 01 00 00    	je     4862b4
  486128:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  48612c:	48 89 c7             	mov    rdi,rax
  48612f:	e8 16 58 fd ff       	call   45b94a
  486134:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  486137:	48 83 c2 50          	add    rdx,0x50
  48613b:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  48613e:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  486142:	49 89 d0             	mov    r8,rdx
  486145:	b9 00 00 00 00       	mov    ecx,0x0
  48614a:	ba 70 ad 35 01       	mov    edx,0x135ad70
  48614f:	be 77 ad 35 01       	mov    esi,0x135ad77
  486154:	48 89 c7             	mov    rdi,rax
  486157:	ff d3                	call   rbx
  486159:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  48615c:	85 c0                	test   eax,eax
  48615e:	0f 84 50 01 00 00    	je     4862b4
  486164:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  486168:	48 05 08 01 00 00    	add    rax,0x108
  48616e:	be 80 ad 35 01       	mov    esi,0x135ad80
  486173:	48 89 c7             	mov    rdi,rax
  486176:	e8 f1 c9 01 00       	call   4a2b6c
  48617b:	85 c0                	test   eax,eax
  48617d:	0f 95 c0             	setne  al
  486180:	84 c0                	test   al,al
  486182:	0f 84 1b 01 00 00    	je     4862a3
  486188:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48618c:	48 05 08 01 00 00    	add    rax,0x108
  486192:	be 97 ad 35 01       	mov    esi,0x135ad97
  486197:	48 89 c7             	mov    rdi,rax
  48619a:	e8 99 ca 01 00       	call   4a2c38
  48619f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4861a3:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  4861a8:	74 0d                	je     4861b7
  4861aa:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4861ae:	ff d0                	call   rax
  4861b0:	48 89 05 59 f7 ad 01 	mov    QWORD PTR [rip+0x1adf759],rax        # 1f65910
  4861b7:	48 8b 05 52 f7 ad 01 	mov    rax,QWORD PTR [rip+0x1adf752]        # 1f65910
  4861be:	48 85 c0             	test   rax,rax
  4861c1:	0f 84 cb 00 00 00    	je     486292
  4861c7:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4861cb:	48 89 c7             	mov    rdi,rax
  4861ce:	e8 77 57 fd ff       	call   45b94a
  4861d3:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4861d6:	48 83 c2 50          	add    rdx,0x50
  4861da:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4861dd:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4861e1:	48 83 c2 28          	add    rdx,0x28
  4861e5:	49 89 d0             	mov    r8,rdx
  4861e8:	b9 03 00 00 00       	mov    ecx,0x3
  4861ed:	ba ad ad 35 01       	mov    edx,0x135adad
  4861f2:	be 77 ad 35 01       	mov    esi,0x135ad77
  4861f7:	48 89 c7             	mov    rdi,rax
  4861fa:	ff d3                	call   rbx
  4861fc:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  486200:	48 89 c7             	mov    rdi,rax
  486203:	e8 42 57 fd ff       	call   45b94a
  486208:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  48620b:	48 83 c2 50          	add    rdx,0x50
  48620f:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  486212:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  486216:	48 83 c2 2c          	add    rdx,0x2c
  48621a:	49 89 d0             	mov    r8,rdx
  48621d:	b9 2c 01 00 00       	mov    ecx,0x12c
  486222:	ba b6 ad 35 01       	mov    edx,0x135adb6
  486227:	be 77 ad 35 01       	mov    esi,0x135ad77
  48622c:	48 89 c7             	mov    rdi,rax
  48622f:	ff d3                	call   rbx
  486231:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  486235:	48 89 c7             	mov    rdi,rax
  486238:	e8 0d 57 fd ff       	call   45b94a
  48623d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  486240:	48 83 c2 48          	add    rdx,0x48
  486244:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  486247:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  48624b:	48 83 c2 30          	add    rdx,0x30
  48624f:	41 b9 80 00 00 00    	mov    r9d,0x80
  486255:	49 89 d0             	mov    r8,rdx
  486258:	b9 c6 ad 35 01       	mov    ecx,0x135adc6
  48625d:	ba c7 ad 35 01       	mov    edx,0x135adc7
  486262:	be 77 ad 35 01       	mov    esi,0x135ad77
  486267:	48 89 c7             	mov    rdi,rax
  48626a:	ff d3                	call   rbx
  48626c:	48 8b 05 9d f6 ad 01 	mov    rax,QWORD PTR [rip+0x1adf69d]        # 1f65910
  486273:	48 8b 00             	mov    rax,QWORD PTR [rax]
  486276:	48 8b 00             	mov    rax,QWORD PTR [rax]
  486279:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  48627d:	48 8d 4a 28          	lea    rcx,[rdx+0x28]
  486281:	48 8b 15 88 f6 ad 01 	mov    rdx,QWORD PTR [rip+0x1adf688]        # 1f65910
  486288:	48 89 ce             	mov    rsi,rcx
  48628b:	48 89 d7             	mov    rdi,rdx
  48628e:	ff d0                	call   rax
  486290:	eb 22                	jmp    4862b4
  486292:	bf d8 ad 35 01       	mov    edi,0x135add8
  486297:	e8 cc 5c fc ff       	call   44bf68
  48629c:	bb 00 00 00 00       	mov    ebx,0x0
  4862a1:	eb 37                	jmp    4862da
  4862a3:	bf d8 ad 35 01       	mov    edi,0x135add8
  4862a8:	e8 bb 5c fc ff       	call   44bf68
  4862ad:	bb 00 00 00 00       	mov    ebx,0x0
  4862b2:	eb 26                	jmp    4862da
  4862b4:	bb 01 00 00 00       	mov    ebx,0x1
  4862b9:	eb 1f                	jmp    4862da
  4862bb:	89 d3                	mov    ebx,edx
  4862bd:	49 89 c4             	mov    r12,rax
  4862c0:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4862c4:	48 89 c7             	mov    rdi,rax
  4862c7:	e8 1c 56 fd ff       	call   45b8e8
  4862cc:	4c 89 e0             	mov    rax,r12
  4862cf:	48 63 d3             	movsxd rdx,ebx
  4862d2:	48 89 c7             	mov    rdi,rax
  4862d5:	e8 4e 55 fc ff       	call   44b828
  4862da:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4862de:	48 89 c7             	mov    rdi,rax
  4862e1:	e8 02 56 fd ff       	call   45b8e8
  4862e6:	89 d8                	mov    eax,ebx
  4862e8:	48 83 c4 50          	add    rsp,0x50
  4862ec:	5b                   	pop    rbx
  4862ed:	41 5c                	pop    r12
  4862ef:	c9                   	leave
  4862f0:	c3                   	ret
