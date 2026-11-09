  7b2102:	55                   	push   rbp
  7b2103:	48 89 e5             	mov    rbp,rsp
  7b2106:	48 81 ec a0 00 00 00 	sub    rsp,0xa0
  7b210d:	48 89 bd 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rdi
  7b2114:	89 b5 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],esi
  7b211a:	89 95 70 ff ff ff    	mov    DWORD PTR [rbp-0x90],edx
  7b2120:	89 8d 6c ff ff ff    	mov    DWORD PTR [rbp-0x94],ecx
  7b2126:	8b 45 10             	mov    eax,DWORD PTR [rbp+0x10]
  7b2129:	85 c0                	test   eax,eax
  7b212b:	78 10                	js     7b213d
  7b212d:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  7b2130:	48 8b 05 19 91 6d 01 	mov    rax,QWORD PTR [rip+0x16d9119]        # 1e8b250
  7b2137:	8b 00                	mov    eax,DWORD PTR [rax]
  7b2139:	39 c2                	cmp    edx,eax
  7b213b:	7c 0a                	jl     7b2147
  7b213d:	b8 ff ff ff ff       	mov    eax,0xffffffff
  7b2142:	e9 f8 02 00 00       	jmp    7b243f
  7b2147:	8b 45 14             	mov    eax,DWORD PTR [rbp+0x14]
  7b214a:	85 c0                	test   eax,eax
  7b214c:	79 0a                	jns    7b2158
  7b214e:	b8 ff ff ff ff       	mov    eax,0xffffffff
  7b2153:	e9 e7 02 00 00       	jmp    7b243f
  7b2158:	8b 95 74 ff ff ff    	mov    edx,DWORD PTR [rbp-0x8c]
  7b215e:	48 8d 45 80          	lea    rax,[rbp-0x80]
  7b2162:	48 8b 0d 47 b2 6d 01 	mov    rcx,QWORD PTR [rip+0x16db247]        # 1e8d3b0
  7b2169:	48 89 ce             	mov    rsi,rcx
  7b216c:	48 89 c7             	mov    rdi,rax
  7b216f:	e8 3c 7b 00 00       	call   7b9cb0
  7b2174:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  7b2177:	85 c0                	test   eax,eax
  7b2179:	75 0a                	jne    7b2185
  7b217b:	b8 ff ff ff ff       	mov    eax,0xffffffff
  7b2180:	e9 ba 02 00 00       	jmp    7b243f
  7b2185:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b218c:	48 89 c7             	mov    rdi,rax
  7b218f:	e8 a6 11 00 00       	call   7b333a
  7b2194:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  7b2197:	83 7d f8 00          	cmp    DWORD PTR [rbp-0x8],0x0
  7b219b:	7f 0a                	jg     7b21a7
  7b219d:	b8 ff ff ff ff       	mov    eax,0xffffffff
  7b21a2:	e9 98 02 00 00       	jmp    7b243f
  7b21a7:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b21ae:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b21b2:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b21b5:	48 98                	cdqe
  7b21b7:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b21be:	48 01 c2             	add    rdx,rax
  7b21c1:	8b 85 74 ff ff ff    	mov    eax,DWORD PTR [rbp-0x8c]
  7b21c7:	89 42 04             	mov    DWORD PTR [rdx+0x4],eax
  7b21ca:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  7b21d1:	eb 22                	jmp    7b21f5
  7b21d3:	48 8d 45 80          	lea    rax,[rbp-0x80]
  7b21d7:	48 83 c0 04          	add    rax,0x4
  7b21db:	8b 08                	mov    ecx,DWORD PTR [rax]
  7b21dd:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  7b21e0:	48 8b 05 51 83 6d 01 	mov    rax,QWORD PTR [rip+0x16d8351]        # 1e8a538
  7b21e7:	48 63 d2             	movsxd rdx,edx
  7b21ea:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  7b21ed:	39 c1                	cmp    ecx,eax
  7b21ef:	74 11                	je     7b2202
  7b21f1:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  7b21f5:	83 7d fc 0a          	cmp    DWORD PTR [rbp-0x4],0xa
  7b21f9:	0f 9e c0             	setle  al
  7b21fc:	84 c0                	test   al,al
  7b21fe:	75 d3                	jne    7b21d3
  7b2200:	eb 01                	jmp    7b2203
  7b2202:	90                   	nop
  7b2203:	83 7d fc 0a          	cmp    DWORD PTR [rbp-0x4],0xa
  7b2207:	7e 07                	jle    7b2210
  7b2209:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  7b2210:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b2217:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b221b:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b221e:	48 98                	cdqe
  7b2220:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b2227:	48 01 c2             	add    rdx,rax
  7b222a:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  7b222d:	89 42 08             	mov    DWORD PTR [rdx+0x8],eax
  7b2230:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b2237:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b223b:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b223e:	48 98                	cdqe
  7b2240:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b2247:	48 01 c2             	add    rdx,rax
  7b224a:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  7b224d:	89 42 34             	mov    DWORD PTR [rdx+0x34],eax
  7b2250:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b2257:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b225b:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b225e:	48 98                	cdqe
  7b2260:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b2267:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b226b:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  7b226f:	48 83 c2 28          	add    rdx,0x28
  7b2273:	48 89 d6             	mov    rsi,rdx
  7b2276:	48 89 c7             	mov    rdi,rax
  7b2279:	e8 c2 8a ff ff       	call   7aad40
  7b227e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b2285:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b2289:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b228c:	48 98                	cdqe
  7b228e:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b2295:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b2299:	c7 40 2c 00 00 00 00 	mov    DWORD PTR [rax+0x2c],0x0
  7b22a0:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b22a7:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b22ab:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b22ae:	48 98                	cdqe
  7b22b0:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b22b7:	48 01 c2             	add    rdx,rax
  7b22ba:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  7b22bd:	89 82 88 00 00 00    	mov    DWORD PTR [rdx+0x88],eax
  7b22c3:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b22ca:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b22ce:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b22d1:	48 98                	cdqe
  7b22d3:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b22da:	48 01 c2             	add    rdx,rax
  7b22dd:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b22e0:	89 42 0c             	mov    DWORD PTR [rdx+0xc],eax
  7b22e3:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b22ea:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b22ee:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b22f1:	48 98                	cdqe
  7b22f3:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b22fa:	48 01 c2             	add    rdx,rax
  7b22fd:	8b 45 10             	mov    eax,DWORD PTR [rbp+0x10]
  7b2300:	89 42 14             	mov    DWORD PTR [rdx+0x14],eax
  7b2303:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b230a:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b230e:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b2311:	48 98                	cdqe
  7b2313:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b231a:	48 01 c2             	add    rdx,rax
  7b231d:	8b 45 14             	mov    eax,DWORD PTR [rbp+0x14]
  7b2320:	89 42 18             	mov    DWORD PTR [rdx+0x18],eax
  7b2323:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b232a:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b232e:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b2331:	48 98                	cdqe
  7b2333:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b233a:	48 01 c2             	add    rdx,rax
  7b233d:	8b 45 18             	mov    eax,DWORD PTR [rbp+0x18]
  7b2340:	89 42 1c             	mov    DWORD PTR [rdx+0x1c],eax
  7b2343:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b234a:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b234e:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b2351:	48 98                	cdqe
  7b2353:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b235a:	48 01 c2             	add    rdx,rax
  7b235d:	8b 45 1c             	mov    eax,DWORD PTR [rbp+0x1c]
  7b2360:	89 42 20             	mov    DWORD PTR [rdx+0x20],eax
  7b2363:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b236a:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b236e:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b2371:	48 98                	cdqe
  7b2373:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b237a:	48 01 c2             	add    rdx,rax
  7b237d:	8b 45 20             	mov    eax,DWORD PTR [rbp+0x20]
  7b2380:	89 42 24             	mov    DWORD PTR [rdx+0x24],eax
  7b2383:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b238a:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b238e:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b2391:	48 98                	cdqe
  7b2393:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b239a:	48 01 c2             	add    rdx,rax
  7b239d:	8b 45 24             	mov    eax,DWORD PTR [rbp+0x24]
  7b23a0:	89 42 28             	mov    DWORD PTR [rdx+0x28],eax
  7b23a3:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b23aa:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b23ae:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b23b1:	48 98                	cdqe
  7b23b3:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b23ba:	48 01 c2             	add    rdx,rax
  7b23bd:	8b 85 70 ff ff ff    	mov    eax,DWORD PTR [rbp-0x90]
  7b23c3:	89 42 6c             	mov    DWORD PTR [rdx+0x6c],eax
  7b23c6:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b23cd:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b23d1:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b23d4:	48 98                	cdqe
  7b23d6:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b23dd:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b23e1:	c7 40 70 ff ff ff ff 	mov    DWORD PTR [rax+0x70],0xffffffff
  7b23e8:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b23ef:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b23f3:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b23f6:	48 98                	cdqe
  7b23f8:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b23ff:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b2403:	c7 40 74 00 00 00 00 	mov    DWORD PTR [rax+0x74],0x0
  7b240a:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  7b2410:	8b 4d f8             	mov    ecx,DWORD PTR [rbp-0x8]
  7b2413:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b241a:	89 ce                	mov    esi,ecx
  7b241c:	48 89 c7             	mov    rdi,rax
  7b241f:	e8 1e 00 00 00       	call   7b2442
  7b2424:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b242b:	48 8d 50 18          	lea    rdx,[rax+0x18]
  7b242f:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b2432:	89 c6                	mov    esi,eax
  7b2434:	48 89 d7             	mov    rdi,rdx
  7b2437:	e8 82 ed 7a 00       	call   f611be
  7b243c:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7b243f:	c9                   	leave
  7b2440:	c3                   	ret
