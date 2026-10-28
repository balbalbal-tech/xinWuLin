
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005c2ecc:
  5c2ecc:	55                   	push   rbp
  5c2ecd:	48 89 e5             	mov    rbp,rsp
  5c2ed0:	53                   	push   rbx
  5c2ed1:	48 83 ec 48          	sub    rsp,0x48
  5c2ed5:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  5c2ed9:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  5c2edc:	89 55 b0             	mov    DWORD PTR [rbp-0x50],edx
  5c2edf:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  5c2ee6:	00 
  5c2ee7:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  5c2eee:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  5c2ef2:	0f 85 aa 00 00 00    	jne    5c2fa2
  5c2ef8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c2efc:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5c2f03:	66 85 c0             	test   ax,ax
  5c2f06:	7e 4d                	jle    5c2f55
  5c2f08:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c2f0c:	0f b6 80 96 13 00 00 	movzx  eax,BYTE PTR [rax+0x1396]
  5c2f13:	0f b6 d0             	movzx  edx,al
  5c2f16:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c2f1a:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5c2f21:	98                   	cwde
  5c2f22:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5c2f28:	b9 00 00 00 00       	mov    ecx,0x0
  5c2f2d:	89 c6                	mov    esi,eax
  5c2f2f:	48 8b 05 ea a9 8c 01 	mov    rax,QWORD PTR [rip+0x18ca9ea]        # 1e8d920
  5c2f36:	48 89 c7             	mov    rdi,rax
  5c2f39:	e8 02 d2 0f 00       	call   6c0140
  5c2f3e:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5c2f42:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c2f46:	0f b6 80 96 13 00 00 	movzx  eax,BYTE PTR [rax+0x1396]
  5c2f4d:	0f b6 c0             	movzx  eax,al
  5c2f50:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5c2f53:	eb 79                	jmp    5c2fce
  5c2f55:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c2f59:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5c2f60:	0f be d0             	movsx  edx,al
  5c2f63:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c2f67:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5c2f6e:	98                   	cwde
  5c2f6f:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5c2f75:	b9 00 00 00 00       	mov    ecx,0x0
  5c2f7a:	89 c6                	mov    esi,eax
  5c2f7c:	48 8b 05 9d a9 8c 01 	mov    rax,QWORD PTR [rip+0x18ca99d]        # 1e8d920
  5c2f83:	48 89 c7             	mov    rdi,rax
  5c2f86:	e8 b5 d1 0f 00       	call   6c0140
  5c2f8b:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5c2f8f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c2f93:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5c2f9a:	0f be c0             	movsx  eax,al
  5c2f9d:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5c2fa0:	eb 2c                	jmp    5c2fce
  5c2fa2:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  5c2fa5:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5c2fa8:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5c2fae:	b9 00 00 00 00       	mov    ecx,0x0
  5c2fb3:	89 c6                	mov    esi,eax
  5c2fb5:	48 8b 05 64 a9 8c 01 	mov    rax,QWORD PTR [rip+0x18ca964]        # 1e8d920
  5c2fbc:	48 89 c7             	mov    rdi,rax
  5c2fbf:	e8 7c d1 0f 00       	call   6c0140
  5c2fc4:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5c2fc8:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5c2fcb:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5c2fce:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5c2fd3:	0f 84 80 02 00 00    	je     5c3259
  5c2fd9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c2fdd:	48 89 c7             	mov    rdi,rax
  5c2fe0:	e8 d7 18 f1 ff       	call   4d48bc
  5c2fe5:	89 c3                	mov    ebx,eax
  5c2fe7:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  5c2fea:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5c2fee:	41 b8 00 00 00 00    	mov    r8d,0x0
  5c2ff4:	b9 00 00 00 00       	mov    ecx,0x0
  5c2ff9:	89 de                	mov    esi,ebx
  5c2ffb:	48 89 c7             	mov    rdi,rax
  5c2ffe:	e8 19 ba 0d 00       	call   69ea1c
  5c3003:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c3007:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c300d:	be 7e 00 00 00       	mov    esi,0x7e
  5c3012:	48 89 c7             	mov    rdi,rax
  5c3015:	e8 20 18 f1 ff       	call   4d483a
  5c301a:	85 c0                	test   eax,eax
  5c301c:	7f 1b                	jg     5c3039
  5c301e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c3022:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c3028:	be 5a 01 00 00       	mov    esi,0x15a
  5c302d:	48 89 c7             	mov    rdi,rax
  5c3030:	e8 05 18 f1 ff       	call   4d483a
  5c3035:	85 c0                	test   eax,eax
  5c3037:	7e 1c                	jle    5c3055
  5c3039:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c303d:	be 00 40 00 00       	mov    esi,0x4000
  5c3042:	48 89 c7             	mov    rdi,rax
  5c3045:	e8 98 18 f1 ff       	call   4d48e2
  5c304a:	85 c0                	test   eax,eax
  5c304c:	75 07                	jne    5c3055
  5c304e:	b8 01 00 00 00       	mov    eax,0x1
  5c3053:	eb 05                	jmp    5c305a
  5c3055:	b8 00 00 00 00       	mov    eax,0x0
  5c305a:	84 c0                	test   al,al
  5c305c:	0f 84 f8 01 00 00    	je     5c325a
  5c3062:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  5c3069:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c306d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c3073:	be 02 00 00 00       	mov    esi,0x2
  5c3078:	48 89 c7             	mov    rdi,rax
  5c307b:	e8 ba 17 f1 ff       	call   4d483a
  5c3080:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5c3083:	81 7d e4 10 27 00 00 	cmp    DWORD PTR [rbp-0x1c],0x2710
  5c308a:	7e 37                	jle    5c30c3
  5c308c:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  5c308f:	ba d3 4d 62 10       	mov    edx,0x10624dd3
  5c3094:	89 c8                	mov    eax,ecx
  5c3096:	f7 ea                	imul   edx
  5c3098:	c1 fa 06             	sar    edx,0x6
  5c309b:	89 c8                	mov    eax,ecx
  5c309d:	c1 f8 1f             	sar    eax,0x1f
  5c30a0:	89 d3                	mov    ebx,edx
  5c30a2:	29 c3                	sub    ebx,eax
  5c30a4:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c30a8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c30ae:	be 7e 00 00 00       	mov    esi,0x7e
  5c30b3:	48 89 c7             	mov    rdi,rax
  5c30b6:	e8 7f 17 f1 ff       	call   4d483a
  5c30bb:	0f af c3             	imul   eax,ebx
  5c30be:	01 45 e0             	add    DWORD PTR [rbp-0x20],eax
  5c30c1:	eb 37                	jmp    5c30fa
  5c30c3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c30c7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c30cd:	be 7e 00 00 00       	mov    esi,0x7e
  5c30d2:	48 89 c7             	mov    rdi,rax
  5c30d5:	e8 60 17 f1 ff       	call   4d483a
  5c30da:	89 c1                	mov    ecx,eax
  5c30dc:	0f af 4d e4          	imul   ecx,DWORD PTR [rbp-0x1c]
  5c30e0:	ba d3 4d 62 10       	mov    edx,0x10624dd3
  5c30e5:	89 c8                	mov    eax,ecx
  5c30e7:	f7 ea                	imul   edx
  5c30e9:	c1 fa 06             	sar    edx,0x6
  5c30ec:	89 c8                	mov    eax,ecx
  5c30ee:	c1 f8 1f             	sar    eax,0x1f
  5c30f1:	89 d1                	mov    ecx,edx
  5c30f3:	29 c1                	sub    ecx,eax
  5c30f5:	89 c8                	mov    eax,ecx
  5c30f7:	01 45 e0             	add    DWORD PTR [rbp-0x20],eax
  5c30fa:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c30fe:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c3104:	be 5a 01 00 00       	mov    esi,0x15a
  5c3109:	48 89 c7             	mov    rdi,rax
  5c310c:	e8 29 17 f1 ff       	call   4d483a
  5c3111:	01 45 e0             	add    DWORD PTR [rbp-0x20],eax
  5c3114:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  5c3118:	0f 8e 3c 01 00 00    	jle    5c325a
  5c311e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c3122:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5c3125:	89 90 48 12 00 00    	mov    DWORD PTR [rax+0x1248],edx
  5c312b:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5c312e:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  5c3131:	7e 06                	jle    5c3139
  5c3133:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5c3136:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5c3139:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  5c313d:	0f 8e 17 01 00 00    	jle    5c325a
  5c3143:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5c3146:	89 c2                	mov    edx,eax
  5c3148:	f7 da                	neg    edx
  5c314a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c314e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c3154:	b9 01 00 00 00       	mov    ecx,0x1
  5c3159:	be 02 00 00 00       	mov    esi,0x2
  5c315e:	48 89 c7             	mov    rdi,rax
  5c3161:	e8 7a 7a 04 00       	call   60abe0
  5c3166:	c6 45 c0 35          	mov    BYTE PTR [rbp-0x40],0x35
  5c316a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c316e:	48 89 c7             	mov    rdi,rax
  5c3171:	e8 54 6d ef ff       	call   4b9eca
  5c3176:	89 45 c1             	mov    DWORD PTR [rbp-0x3f],eax
  5c3179:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5c317c:	89 45 c5             	mov    DWORD PTR [rbp-0x3b],eax
  5c317f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c3183:	48 89 c7             	mov    rdi,rax
  5c3186:	e8 63 6d ef ff       	call   4b9eee
  5c318b:	85 c0                	test   eax,eax
  5c318d:	74 07                	je     5c3196
  5c318f:	b8 00 00 00 00       	mov    eax,0x0
  5c3194:	eb 05                	jmp    5c319b
  5c3196:	b8 02 00 00 00       	mov    eax,0x2
  5c319b:	88 45 c9             	mov    BYTE PTR [rbp-0x37],al
  5c319e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c31a2:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  5c31a6:	41 b8 64 00 00 00    	mov    r8d,0x64
  5c31ac:	b9 0a 00 00 00       	mov    ecx,0xa
  5c31b1:	48 89 c6             	mov    rsi,rax
  5c31b4:	48 8b 05 2d 98 8c 01 	mov    rax,QWORD PTR [rip+0x18c982d]        # 1e8c9e8
  5c31bb:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5c31c2:	e8 83 52 08 00       	call   64844a
  5c31c7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c31cb:	8b 80 60 18 00 00    	mov    eax,DWORD PTR [rax+0x1860]
  5c31d1:	85 c0                	test   eax,eax
  5c31d3:	0f 88 81 00 00 00    	js     5c325a
  5c31d9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c31dd:	8b 90 60 18 00 00    	mov    edx,DWORD PTR [rax+0x1860]
  5c31e3:	48 8b 05 de b2 8c 01 	mov    rax,QWORD PTR [rip+0x18cb2de]        # 1e8e4c8
  5c31ea:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5c31f1:	89 d6                	mov    esi,edx
  5c31f3:	48 89 c7             	mov    rdi,rax
  5c31f6:	e8 33 82 ef ff       	call   4bb42e
  5c31fb:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5c31ff:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5c3204:	74 21                	je     5c3227
  5c3206:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5c320a:	48 89 c7             	mov    rdi,rax
  5c320d:	e8 b8 6c ef ff       	call   4b9eca
  5c3212:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5c3216:	8b 92 8c 18 00 00    	mov    edx,DWORD PTR [rdx+0x188c]
  5c321c:	39 d0                	cmp    eax,edx
  5c321e:	75 07                	jne    5c3227
  5c3220:	b8 01 00 00 00       	mov    eax,0x1
  5c3225:	eb 05                	jmp    5c322c
  5c3227:	b8 00 00 00 00       	mov    eax,0x0
  5c322c:	84 c0                	test   al,al
  5c322e:	74 2a                	je     5c325a
  5c3230:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c3234:	8b 80 60 18 00 00    	mov    eax,DWORD PTR [rax+0x1860]
  5c323a:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5c323e:	48 8d 9a 40 12 00 00 	lea    rbx,[rdx+0x1240]
  5c3245:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5c3248:	b9 00 00 00 00       	mov    ecx,0x0
  5c324d:	89 c6                	mov    esi,eax
  5c324f:	48 89 df             	mov    rdi,rbx
  5c3252:	e8 ef d7 01 00       	call   5e0a46
  5c3257:	eb 01                	jmp    5c325a
  5c3259:	90                   	nop
  5c325a:	48 83 c4 48          	add    rsp,0x48
  5c325e:	5b                   	pop    rbx
  5c325f:	c9                   	leave
  5c3260:	c3                   	ret
