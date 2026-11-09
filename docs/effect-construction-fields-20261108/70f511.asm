
../missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

000000000070f511 <.data+0x30f511>:
  70f511:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  70f515:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  70f51c:	3c 0c                	cmp    al,0xc
  70f51e:	75 30                	jne    0x70f550
  70f520:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  70f523:	89 c6                	mov    esi,eax
  70f525:	48 8b 05 f4 e3 77 01 	mov    rax,QWORD PTR [rip+0x177e3f4]        # 0x1e8d920
  70f52c:	48 89 c7             	mov    rdi,rax
  70f52f:	e8 a6 71 f0 ff       	call   0x6166da
  70f534:	89 c6                	mov    esi,eax
  70f536:	48 8b 05 e3 e3 77 01 	mov    rax,QWORD PTR [rip+0x177e3e3]        # 0x1e8d920
  70f53d:	48 89 c7             	mov    rdi,rax
  70f540:	e8 83 47 fb ff       	call   0x6c3cc8
  70f545:	85 c0                	test   eax,eax
  70f547:	74 07                	je     0x70f550
  70f549:	b8 01 00 00 00       	mov    eax,0x1
  70f54e:	eb 05                	jmp    0x70f555
  70f550:	b8 00 00 00 00       	mov    eax,0x0
  70f555:	84 c0                	test   al,al
  70f557:	74 0b                	je     0x70f564
  70f559:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f55d:	c6 80 dc 00 00 00 01 	mov    BYTE PTR [rax+0xdc],0x1
  70f564:	81 7d c0 0f 27 00 00 	cmp    DWORD PTR [rbp-0x40],0x270f
  70f56b:	0f 87 c7 00 00 00    	ja     0x70f638
  70f571:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  70f574:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  70f57a:	b9 00 00 00 00       	mov    ecx,0x0
  70f57f:	ba 01 00 00 00       	mov    edx,0x1
  70f584:	89 c6                	mov    esi,eax
  70f586:	48 8b 05 93 e3 77 01 	mov    rax,QWORD PTR [rip+0x177e393]        # 0x1e8d920
  70f58d:	48 89 c7             	mov    rdi,rax
  70f590:	e8 ab 0b fb ff       	call   0x6c0140
  70f595:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  70f599:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  70f59e:	0f 84 94 00 00 00    	je     0x70f638
  70f5a4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  70f5a8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f5ab:	48 83 c0 10          	add    rax,0x10
  70f5af:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f5b2:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  70f5b6:	be 18 00 00 00       	mov    esi,0x18
  70f5bb:	48 89 d7             	mov    rdi,rdx
  70f5be:	ff d0                	call   rax
  70f5c0:	89 c2                	mov    edx,eax
  70f5c2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f5c6:	88 50 30             	mov    BYTE PTR [rax+0x30],dl
  70f5c9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  70f5cd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f5d0:	48 83 c0 10          	add    rax,0x10
  70f5d4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f5d7:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  70f5db:	be 19 00 00 00       	mov    esi,0x19
  70f5e0:	48 89 d7             	mov    rdi,rdx
  70f5e3:	ff d0                	call   rax
  70f5e5:	89 c2                	mov    edx,eax
  70f5e7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f5eb:	88 50 31             	mov    BYTE PTR [rax+0x31],dl
  70f5ee:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  70f5f2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f5f5:	48 83 c0 10          	add    rax,0x10
  70f5f9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f5fc:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  70f600:	be 06 00 00 00       	mov    esi,0x6
  70f605:	48 89 d7             	mov    rdi,rdx
  70f608:	ff d0                	call   rax
  70f60a:	89 c2                	mov    edx,eax
  70f60c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f610:	88 50 32             	mov    BYTE PTR [rax+0x32],dl
  70f613:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  70f617:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f61a:	48 83 c0 10          	add    rax,0x10
  70f61e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f621:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  70f625:	be 07 00 00 00       	mov    esi,0x7
  70f62a:	48 89 d7             	mov    rdi,rdx
  70f62d:	ff d0                	call   rax
  70f62f:	89 c2                	mov    edx,eax
  70f631:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f635:	88 50 33             	mov    BYTE PTR [rax+0x33],dl
  70f638:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  70f63b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f63f:	89 50 2c             	mov    DWORD PTR [rax+0x2c],edx
  70f642:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f646:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  70f649:	89 50 1c             	mov    DWORD PTR [rax+0x1c],edx
  70f64c:	8b 45 38             	mov    eax,DWORD PTR [rbp+0x38]
  70f64f:	89 c2                	mov    edx,eax
  70f651:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f655:	88 50 35             	mov    BYTE PTR [rax+0x35],dl
  70f658:	8b 55 28             	mov    edx,DWORD PTR [rbp+0x28]
  70f65b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f65f:	89 50 20             	mov    DWORD PTR [rax+0x20],edx
