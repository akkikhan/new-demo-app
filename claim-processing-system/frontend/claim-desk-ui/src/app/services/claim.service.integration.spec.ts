import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { ClaimService } from './claim.service';
import { ClaimDto, CreateClaimDto, ClaimType, ClaimPriority } from '../api/api-types';

describe('ClaimService Integration Tests', () => {
  let service: ClaimService;
  let httpMock: HttpTestingController;
  const apiUrl = 'http://localhost:5108/api';

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [ClaimService]
    });
    service = TestBed.inject(ClaimService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  describe('Contract Validation Tests', () => {
    it('should validate getAllClaims response contract', () => {
      const mockClaims: ClaimDto[] = [
        {
          id: 1,
          claimNumber: 'CLM-001',
          title: 'Test Claim',
          description: 'Test description',
          type: ClaimType.Medical,
          status: 0, // Pending
          priority: ClaimPriority.Medium,
          amount: 1000.00,
          createdAt: '2025-09-03T10:00:00Z',
          updatedAt: '2025-09-03T10:00:00Z',
          createdBy: 'test-user',
          createdByEmail: 'test@example.com',
          assignedTo: 'admin',
          assignedToEmail: 'admin@example.com',
          documentCount: 0,
          commentCount: 0
        }
      ];

      service.getAllClaims().subscribe((claims: ClaimDto[]) => {
        // Validate contract structure
        expect(claims).toBeInstanceOf(Array);
        expect(claims.length).toBe(1);
        
        const claim = claims[0];
        // Validate all required properties exist
        expect(claim.id).toBeDefined();
        expect(claim.claimNumber).toBeDefined();
        expect(claim.title).toBeDefined();
        expect(claim.status).toBeDefined();
        expect(claim.priority).toBeDefined();
        expect(claim.type).toBeDefined();
        expect(claim.amount).toBeDefined();
        expect(claim.createdAt).toBeDefined();
        expect(claim.updatedAt).toBeDefined();
        expect(claim.createdBy).toBeDefined();
        expect(claim.createdByEmail).toBeDefined();
        expect(claim.documentCount).toBeDefined();
        expect(claim.commentCount).toBeDefined();
        
        // Validate property types
        expect(typeof claim.id).toBe('number');
        expect(typeof claim.claimNumber).toBe('string');
        expect(typeof claim.title).toBe('string');
        expect(typeof claim.amount).toBe('number');
        expect(typeof claim.createdAt).toBe('string');
        expect(typeof claim.updatedAt).toBe('string');
        expect(typeof claim.createdBy).toBe('string');
        expect(typeof claim.createdByEmail).toBe('string');
        expect(typeof claim.documentCount).toBe('number');
        expect(typeof claim.commentCount).toBe('number');
        
        // Validate enum values
        expect(Object.values(ClaimType)).toContain(claim.type);
        expect(Object.values(ClaimPriority)).toContain(claim.priority);
      });

      const req = httpMock.expectOne(`${apiUrl}/claims`);
      expect(req.request.method).toBe('GET');
      req.flush(mockClaims);
    });

    it('should validate createClaim request/response contract', () => {
      const newClaim: CreateClaimDto = {
        title: 'New Test Claim',
        description: 'New test description',
        type: ClaimType.Dental,
        priority: ClaimPriority.High,
        amount: 2500.00
      };

      const expectedResponse: ClaimDto = {
        id: 2,
        claimNumber: 'CLM-002',
        title: newClaim.title,
        description: newClaim.description,
        type: newClaim.type,
        status: 0, // Pending
        priority: newClaim.priority,
        amount: newClaim.amount,
        createdAt: '2025-09-03T10:30:00Z',
        updatedAt: '2025-09-03T10:30:00Z',
        createdBy: 'test-user',
        createdByEmail: 'test@example.com',
        documentCount: 0,
        commentCount: 0
      };

      service.createClaim(newClaim).subscribe(response => {
        // Validate response structure matches expected
        expect(response.id).toBeDefined();
        expect(response.claimNumber).toBeDefined();
        expect(response.title).toBe(newClaim.title);
        expect(response.description).toBe(newClaim.description);
        expect(response.type).toBe(newClaim.type);
        expect(response.priority).toBe(newClaim.priority);
        expect(response.amount).toBe(newClaim.amount);
        expect(response.createdAt).toBeDefined();
        expect(response.createdByEmail).toBeDefined();
      });

      const req = httpMock.expectOne(`${apiUrl}/claims`);
      expect(req.request.method).toBe('POST');
      
      // Validate request body structure
      const requestBody = req.request.body;
      expect(requestBody.title).toBe(newClaim.title);
      expect(requestBody.description).toBe(newClaim.description);
      expect(requestBody.type).toBe(newClaim.type);
      expect(requestBody.priority).toBe(newClaim.priority);
      expect(requestBody.amount).toBe(newClaim.amount);
      
      req.flush(expectedResponse);
    });

    it('should catch missing property mismatches', () => {
      // This test will fail if backend removes a property we expect
      const incompleteResponse = {
        id: 1,
        claimNumber: 'CLM-001',
        title: 'Test Claim',
        // Missing description, type, status, priority, amount, createdAt, createdByEmail
      };

      service.getAllClaims().subscribe(
        (claims: ClaimDto[]) => {
          const claim = claims[0];
          // These will fail if properties are missing
          expect(claim.type).toBeDefined();
          expect(claim.status).toBeDefined();
          expect(claim.priority).toBeDefined();
          expect(claim.amount).toBeDefined();
          expect(claim.createdAt).toBeDefined();
          expect(claim.createdByEmail).toBeDefined();
        },
        (error: any) => {
          // Test will catch if backend returns unexpected structure
          fail('Backend returned incomplete response: ' + error);
        }
      );

      const req = httpMock.expectOne(`${apiUrl}/claims`);
      req.flush([incompleteResponse]);
    });

    it('should catch property type mismatches', () => {
      const wrongTypeResponse = [
        {
          id: "1", // Wrong type - should be number
          claimNumber: 123, // Wrong type - should be string
          title: 'Test Claim',
          description: 'Test description',
          type: 'Medical', // Wrong type - should be enum value
          status: 'Pending', // Wrong type - should be number
          priority: 2,
          amount: "1000.00", // Wrong type - should be number
          createdAt: new Date(), // Wrong type - should be string
          updatedAt: new Date(), // Wrong type - should be string
          createdBy: 'test-user',
          createdByEmail: 'test@example.com',
          documentCount: "0", // Wrong type - should be number
          commentCount: "0" // Wrong type - should be number
        }
      ];

      service.getAllClaims().subscribe((claims: ClaimDto[]) => {
        const claim = claims[0];
        
        // These will catch type mismatches
        expect(typeof claim.id).toBe('number');
        expect(typeof claim.claimNumber).toBe('string');
        expect(typeof claim.amount).toBe('number');
        expect(typeof claim.createdAt).toBe('string');
        expect(typeof claim.updatedAt).toBe('string');
        expect(typeof claim.documentCount).toBe('number');
        expect(typeof claim.commentCount).toBe('number');
      });

      const req = httpMock.expectOne(`${apiUrl}/claims`);
      req.flush(wrongTypeResponse);
    });
  });

  describe('Error Handling Tests', () => {
    it('should handle 400 Bad Request errors', () => {
      const invalidClaim: CreateClaimDto = {
        title: '', // Invalid - empty title
        description: 'Test',
        type: ClaimType.Medical,
        priority: ClaimPriority.Low,
        amount: -100 // Invalid - negative amount
      };

      service.createClaim(invalidClaim).subscribe(
        response => fail('Should have failed with validation error'),
        error => {
          expect(error.status).toBe(400);
          expect(error.error).toBeDefined();
        }
      );

      const req = httpMock.expectOne(`${apiUrl}/claims`);
      req.flush({ message: 'Validation failed' }, { status: 400, statusText: 'Bad Request' });
    });

    it('should handle 401 Unauthorized errors', () => {
      service.getAllClaims().subscribe(
        (response: any) => fail('Should have failed with auth error'),
        (error: any) => {
          expect(error.status).toBe(401);
        }
      );

      const req = httpMock.expectOne(`${apiUrl}/claims`);
      req.flush({ message: 'Unauthorized' }, { status: 401, statusText: 'Unauthorized' });
    });
  });
});
