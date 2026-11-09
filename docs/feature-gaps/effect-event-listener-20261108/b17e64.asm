Static verified ELF disassembly; nearest-symbol annotations removed.

  b17e64:	55                   	push   rbp
  b17e65:	48 89 e5             	mov    rbp,rsp
  b17e68:	41 54                	push   r12
  b17e6a:	53                   	push   rbx
  b17e6b:	48 81 ec 00 01 00 00 	sub    rsp,0x100
  b17e72:	48 89 bd 18 ff ff ff 	mov    QWORD PTR [rbp-0xe8],rdi
  b17e79:	89 b5 14 ff ff ff    	mov    DWORD PTR [rbp-0xec],esi
  b17e7f:	48 89 95 08 ff ff ff 	mov    QWORD PTR [rbp-0xf8],rdx
  b17e86:	89 8d 04 ff ff ff    	mov    DWORD PTR [rbp-0xfc],ecx
  b17e8c:	44 89 85 00 ff ff ff 	mov    DWORD PTR [rbp-0x100],r8d
  b17e93:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  b17e9a:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  b17e9e:	48 85 c0             	test   rax,rax
  b17ea1:	0f 84 a6 04 00 00    	je     b1834d
  b17ea7:	83 bd 14 ff ff ff 00 	cmp    DWORD PTR [rbp-0xec],0x0
  b17eae:	0f 88 9c 04 00 00    	js     b18350
  b17eb4:	83 bd 14 ff ff ff 06 	cmp    DWORD PTR [rbp-0xec],0x6
  b17ebb:	0f 8f 92 04 00 00    	jg     b18353
  b17ec1:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  b17ec8:	48 89 c7             	mov    rdi,rax
  b17ecb:	e8 06 6c 00 00       	call   b1ead6
  b17ed0:	84 c0                	test   al,al
  b17ed2:	0f 85 7e 04 00 00    	jne    b18356
  b17ed8:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  b17edf:	48 89 c7             	mov    rdi,rax
  b17ee2:	e8 bd c5 9d ff       	call   4f44a4
  b17ee7:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  b17eee:	48 89 c7             	mov    rdi,rax
  b17ef1:	e8 ae c5 9d ff       	call   4f44a4
  b17ef6:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  b17efd:	48 89 c7             	mov    rdi,rax
  b17f00:	e8 d1 6a 00 00       	call   b1e9d6
  b17f05:	48 89 85 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],rax
  b17f0c:	e9 f0 02 00 00       	jmp    b18201
  b17f11:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  b17f18:	48 89 c7             	mov    rdi,rax
  b17f1b:	e8 46 6b 00 00       	call   b1ea66
  b17f20:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b17f23:	48 85 c0             	test   rax,rax
  b17f26:	74 21                	je     b17f49
  b17f28:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  b17f2f:	48 89 c7             	mov    rdi,rax
  b17f32:	e8 2f 6b 00 00       	call   b1ea66
  b17f37:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b17f3a:	0f b7 40 22          	movzx  eax,WORD PTR [rax+0x22]
  b17f3e:	0f b7 c0             	movzx  eax,ax
  b17f41:	3b 85 14 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xec]
  b17f47:	74 07                	je     b17f50
  b17f49:	b8 01 00 00 00       	mov    eax,0x1
  b17f4e:	eb 05                	jmp    b17f55
  b17f50:	b8 00 00 00 00       	mov    eax,0x0
  b17f55:	84 c0                	test   al,al
  b17f57:	0f 85 94 02 00 00    	jne    b181f1
  b17f5d:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  b17f64:	48 89 c7             	mov    rdi,rax
  b17f67:	e8 fa 6a 00 00       	call   b1ea66
  b17f6c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b17f6f:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  b17f72:	89 85 2c ff ff ff    	mov    DWORD PTR [rbp-0xd4],eax
  b17f78:	c6 45 d7 00          	mov    BYTE PTR [rbp-0x29],0x0
  b17f7c:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  b17f83:	48 89 c7             	mov    rdi,rax
  b17f86:	e8 db 6a 00 00       	call   b1ea66
  b17f8b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b17f8e:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  b17f92:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  b17f99:	e9 1b 01 00 00       	jmp    b180b9
  b17f9e:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  b17fa1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b17fa5:	48 63 d2             	movsxd rdx,edx
  b17fa8:	48 8b 44 d0 08       	mov    rax,QWORD PTR [rax+rdx*8+0x8]
  b17fad:	48 85 c0             	test   rax,rax
  b17fb0:	0f 84 ff 00 00 00    	je     b180b5
  b17fb6:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  b17fb9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b17fbd:	48 63 d2             	movsxd rdx,edx
  b17fc0:	48 8b 44 d0 08       	mov    rax,QWORD PTR [rax+rdx*8+0x8]
  b17fc5:	0f b7 40 08          	movzx  eax,WORD PTR [rax+0x8]
  b17fc9:	66 85 c0             	test   ax,ax
  b17fcc:	0f 84 e3 00 00 00    	je     b180b5
  b17fd2:	8b 95 2c ff ff ff    	mov    edx,DWORD PTR [rbp-0xd4]
  b17fd8:	89 d0                	mov    eax,edx
  b17fda:	01 c0                	add    eax,eax
  b17fdc:	8d 14 10             	lea    edx,[rax+rdx*1]
  b17fdf:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  b17fe2:	8d 0c 02             	lea    ecx,[rdx+rax*1]
  b17fe5:	ba fd 85 c0 55       	mov    edx,0x55c085fd
  b17fea:	89 c8                	mov    eax,ecx
  b17fec:	f7 e2                	mul    edx
  b17fee:	89 d0                	mov    eax,edx
  b17ff0:	c1 e8 0b             	shr    eax,0xb
  b17ff3:	69 c0 e2 17 00 00    	imul   eax,eax,0x17e2
  b17ff9:	89 ca                	mov    edx,ecx
  b17ffb:	29 c2                	sub    edx,eax
  b17ffd:	89 d0                	mov    eax,edx
  b17fff:	8b 95 14 ff ff ff    	mov    edx,DWORD PTR [rbp-0xec]
  b18005:	69 d2 e2 17 00 00    	imul   edx,edx,0x17e2
  b1800b:	01 d0                	add    eax,edx
  b1800d:	44 8d 80 20 4e 00 00 	lea    r8d,[rax+0x4e20]
  b18014:	8b 8d 2c ff ff ff    	mov    ecx,DWORD PTR [rbp-0xd4]
  b1801a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  b18021:	48 8b 58 10          	mov    rbx,QWORD PTR [rax+0x10]
  b18025:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  b18028:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b1802c:	48 63 d2             	movsxd rdx,edx
  b1802f:	48 8b 44 d0 08       	mov    rax,QWORD PTR [rax+rdx*8+0x8]
  b18034:	8b bd 04 ff ff ff    	mov    edi,DWORD PTR [rbp-0xfc]
  b1803a:	48 8b 95 08 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xf8]
  b18041:	8b b5 00 ff ff ff    	mov    esi,DWORD PTR [rbp-0x100]
  b18047:	89 34 24             	mov    DWORD PTR [rsp],esi
  b1804a:	41 89 f9             	mov    r9d,edi
  b1804d:	48 89 de             	mov    rsi,rbx
  b18050:	48 89 c7             	mov    rdi,rax
  b18053:	e8 d8 f5 ff ff       	call   b17630
  b18058:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  b1805b:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  b1805e:	83 e0 04             	and    eax,0x4
  b18061:	85 c0                	test   eax,eax
  b18063:	74 42                	je     b180a7
  b18065:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  b18068:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b1806c:	48 63 d2             	movsxd rdx,edx
  b1806f:	48 8b 44 d0 08       	mov    rax,QWORD PTR [rax+rdx*8+0x8]
  b18074:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b18077:	48 83 c0 18          	add    rax,0x18
  b1807b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b1807e:	8b 4d e0             	mov    ecx,DWORD PTR [rbp-0x20]
  b18081:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  b18085:	48 63 c9             	movsxd rcx,ecx
  b18088:	48 8b 54 ca 08       	mov    rdx,QWORD PTR [rdx+rcx*8+0x8]
  b1808d:	48 89 d7             	mov    rdi,rdx
  b18090:	ff d0                	call   rax
  b18092:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b18096:	0f b7 40 20          	movzx  eax,WORD PTR [rax+0x20]
  b1809a:	8d 50 ff             	lea    edx,[rax-0x1]
  b1809d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b180a1:	66 89 50 20          	mov    WORD PTR [rax+0x20],dx
  b180a5:	eb 0e                	jmp    b180b5
  b180a7:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  b180aa:	83 e0 08             	and    eax,0x8
  b180ad:	85 c0                	test   eax,eax
  b180af:	74 04                	je     b180b5
  b180b1:	c6 45 d7 01          	mov    BYTE PTR [rbp-0x29],0x1
  b180b5:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  b180b9:	83 7d e0 02          	cmp    DWORD PTR [rbp-0x20],0x2
  b180bd:	0f 9e c0             	setle  al
  b180c0:	84 c0                	test   al,al
  b180c2:	0f 85 d6 fe ff ff    	jne    b17f9e
  b180c8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b180cc:	0f b7 40 20          	movzx  eax,WORD PTR [rax+0x20]
  b180d0:	66 85 c0             	test   ax,ax
  b180d3:	75 68                	jne    b1813d
  b180d5:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  b180dc:	48 89 c7             	mov    rdi,rax
  b180df:	e8 be 0e b0 ff       	call   618fa2
  b180e4:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  b180e8:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  b180ef:	48 89 c7             	mov    rdi,rax
  b180f2:	e8 ab 0e b0 ff       	call   618fa2
  b180f7:	48 89 c3             	mov    rbx,rax
  b180fa:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  b18101:	48 89 c7             	mov    rdi,rax
  b18104:	e8 99 33 b0 ff       	call   61b4a2
  b18109:	48 8d 95 2c ff ff ff 	lea    rdx,[rbp-0xd4]
  b18110:	48 89 de             	mov    rsi,rbx
  b18113:	48 89 c7             	mov    rdi,rax
  b18116:	e8 d6 69 00 00       	call   b1eaf1
  b1811b:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  b1811f:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  b18123:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  b18127:	48 89 d6             	mov    rsi,rdx
  b1812a:	48 89 c7             	mov    rdi,rax
  b1812d:	e8 01 6a 00 00       	call   b1eb33
  b18132:	84 c0                	test   al,al
  b18134:	74 07                	je     b1813d
  b18136:	b8 01 00 00 00       	mov    eax,0x1
  b1813b:	eb 05                	jmp    b18142
  b1813d:	b8 00 00 00 00       	mov    eax,0x0
  b18142:	84 c0                	test   al,al
  b18144:	74 19                	je     b1815f
  b18146:	48 8d 95 2c ff ff ff 	lea    rdx,[rbp-0xd4]
  b1814d:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  b18154:	48 89 d6             	mov    rsi,rdx
  b18157:	48 89 c7             	mov    rdi,rax
  b1815a:	e8 11 f5 af ff       	call   617670
  b1815f:	80 7d d7 00          	cmp    BYTE PTR [rbp-0x29],0x0
  b18163:	74 68                	je     b181cd
  b18165:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  b1816c:	48 89 c7             	mov    rdi,rax
  b1816f:	e8 2e 0e b0 ff       	call   618fa2
  b18174:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  b18178:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  b1817f:	48 89 c7             	mov    rdi,rax
  b18182:	e8 1b 0e b0 ff       	call   618fa2
  b18187:	48 89 c3             	mov    rbx,rax
  b1818a:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  b18191:	48 89 c7             	mov    rdi,rax
  b18194:	e8 09 33 b0 ff       	call   61b4a2
  b18199:	48 8d 95 2c ff ff ff 	lea    rdx,[rbp-0xd4]
  b181a0:	48 89 de             	mov    rsi,rbx
  b181a3:	48 89 c7             	mov    rdi,rax
  b181a6:	e8 46 69 00 00       	call   b1eaf1
  b181ab:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  b181af:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  b181b3:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  b181b7:	48 89 d6             	mov    rsi,rdx
  b181ba:	48 89 c7             	mov    rdi,rax
  b181bd:	e8 71 69 00 00       	call   b1eb33
  b181c2:	84 c0                	test   al,al
  b181c4:	74 07                	je     b181cd
  b181c6:	b8 01 00 00 00       	mov    eax,0x1
  b181cb:	eb 05                	jmp    b181d2
  b181cd:	b8 00 00 00 00       	mov    eax,0x0
  b181d2:	84 c0                	test   al,al
  b181d4:	74 1c                	je     b181f2
  b181d6:	48 8d 95 2c ff ff ff 	lea    rdx,[rbp-0xd4]
  b181dd:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  b181e4:	48 89 d6             	mov    rsi,rdx
  b181e7:	48 89 c7             	mov    rdi,rax
  b181ea:	e8 81 f4 af ff       	call   617670
  b181ef:	eb 01                	jmp    b181f2
  b181f1:	90                   	nop
  b181f2:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  b181f9:	48 89 c7             	mov    rdi,rax
  b181fc:	e8 45 68 00 00       	call   b1ea46
  b18201:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  b18208:	48 89 c7             	mov    rdi,rax
  b1820b:	e8 ee 67 00 00       	call   b1e9fe
  b18210:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  b18214:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  b18218:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  b1821f:	48 89 d6             	mov    rsi,rdx
  b18222:	48 89 c7             	mov    rdi,rax
  b18225:	e8 fa 67 00 00       	call   b1ea24
  b1822a:	84 c0                	test   al,al
  b1822c:	0f 85 df fc ff ff    	jne    b17f11
  b18232:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  b18239:	eb 3e                	jmp    b18279
  b1823b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  b18242:	48 8b 58 10          	mov    rbx,QWORD PTR [rax+0x10]
  b18246:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  b18249:	48 63 d0             	movsxd rdx,eax
  b1824c:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  b18253:	48 89 d6             	mov    rsi,rdx
  b18256:	48 89 c7             	mov    rdi,rax
  b18259:	e8 8c f4 af ff       	call   6176ea
  b1825e:	8b 00                	mov    eax,DWORD PTR [rax]
  b18260:	48 89 da             	mov    rdx,rbx
  b18263:	89 c6                	mov    esi,eax
  b18265:	48 8b 05 7c 47 37 01 	mov    rax,QWORD PTR [rip+0x137477c]        # 1e8c9e8
  b1826c:	48 8d 78 38          	lea    rdi,[rax+0x38]
  b18270:	e8 0d 89 bf ff       	call   710b82
  b18275:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  b18279:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  b18280:	48 89 c7             	mov    rdi,rax
  b18283:	e8 f6 ea 9d ff       	call   4f6d7e
  b18288:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  b1828b:	0f 9f c0             	setg   al
  b1828e:	84 c0                	test   al,al
  b18290:	75 a9                	jne    b1823b
  b18292:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  b18299:	eb 37                	jmp    b182d2
  b1829b:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b1829e:	48 63 d0             	movsxd rdx,eax
  b182a1:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  b182a8:	48 89 d6             	mov    rsi,rdx
  b182ab:	48 89 c7             	mov    rdi,rax
  b182ae:	e8 37 f4 af ff       	call   6176ea
  b182b3:	8b 00                	mov    eax,DWORD PTR [rax]
  b182b5:	89 c2                	mov    edx,eax
  b182b7:	8b 8d 14 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xec]
  b182bd:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  b182c4:	89 ce                	mov    esi,ecx
  b182c6:	48 89 c7             	mov    rdi,rax
  b182c9:	e8 64 01 00 00       	call   b18432
  b182ce:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  b182d2:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  b182d9:	48 89 c7             	mov    rdi,rax
  b182dc:	e8 9d ea 9d ff       	call   4f6d7e
  b182e1:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  b182e4:	0f 9f c0             	setg   al
  b182e7:	84 c0                	test   al,al
  b182e9:	75 b0                	jne    b1829b
  b182eb:	eb 1c                	jmp    b18309
  b182ed:	89 d3                	mov    ebx,edx
  b182ef:	49 89 c4             	mov    r12,rax
  b182f2:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  b182f9:	48 89 c7             	mov    rdi,rax
  b182fc:	e8 bd c1 9d ff       	call   4f44be
  b18301:	4c 89 e0             	mov    rax,r12
  b18304:	48 63 d3             	movsxd rdx,ebx
  b18307:	eb 11                	jmp    b1831a
  b18309:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  b18310:	48 89 c7             	mov    rdi,rax
  b18313:	e8 a6 c1 9d ff       	call   4f44be
  b18318:	eb 22                	jmp    b1833c
  b1831a:	89 d3                	mov    ebx,edx
  b1831c:	49 89 c4             	mov    r12,rax
  b1831f:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  b18326:	48 89 c7             	mov    rdi,rax
  b18329:	e8 90 c1 9d ff       	call   4f44be
  b1832e:	4c 89 e0             	mov    rax,r12
  b18331:	48 63 d3             	movsxd rdx,ebx
  b18334:	48 89 c7             	mov    rdi,rax
  b18337:	e8 ec 34 93 ff       	call   44b828
  b1833c:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  b18343:	48 89 c7             	mov    rdi,rax
  b18346:	e8 73 c1 9d ff       	call   4f44be
  b1834b:	eb 0a                	jmp    b18357
  b1834d:	90                   	nop
  b1834e:	eb 07                	jmp    b18357
  b18350:	90                   	nop
  b18351:	eb 04                	jmp    b18357
  b18353:	90                   	nop
  b18354:	eb 01                	jmp    b18357
  b18356:	90                   	nop
  b18357:	48 81 c4 00 01 00 00 	add    rsp,0x100
  b1835e:	5b                   	pop    rbx
  b1835f:	41 5c                	pop    r12
  b18361:	c9                   	leave
  b18362:	c3                   	ret
